# Entity Framework: Database-First Design

## Purpose

Use Entity Framework Core as the application's object-relational mapper (ORM), with SQL Server as the source of truth for the database schema. Work with an AI agent to design tables, generate SQL scripts for SQL Server Management Studio (SSMS), and scaffold the resulting database into the application.

## Approach

**Design the schema → generate SQL → apply it in SSMS → scaffold EF Core → implement application behavior.**

This is a **database-first** workflow, also called reverse engineering. Although scaffolding produces C# code, it does not make the workflow code-first. In a code-first workflow, C# models and EF migrations drive database schema changes. Here, reviewed SQL scripts drive schema changes, and EF models are regenerated from the database.

## 1. Design the Tables with an AI Agent

Explain the business requirement and provide relevant existing table definitions and project conventions. Have the agent help determine:

- Tables and their responsibilities.
- Primary keys, foreign keys, and relationships.
- Column names, SQL types, lengths, nullability, and defaults.
- Required constraints and indexes based on expected queries.
- Audit fields that match the project's existing conventions.
- Effects on existing records and other applications that use the database.

Keep the design proportional to the requirement. Add columns and supporting tables for concrete needs rather than hypothetical future features.

Review the proposed design before generating the final SQL. Do not share credentials or production data with the agent when schema definitions and representative examples are sufficient.

## 2. Generate and Apply SQL in SSMS

Ask the agent to produce a complete, reviewable T-SQL script for the agreed design. The script should:

- Match the project's SQL Server version and naming conventions.
- Include the agreed keys, constraints, defaults, and indexes.
- Distinguish initial table creation from changes to existing tables.
- Account for existing data when introducing required columns or constraints.
- Explain any data changes or destructive operations.
- Use transactions and rerun checks where appropriate for the operation.

Select the intended database in SSMS, review the script, and execute it through the project's normal database change process. Verify that the resulting tables and relationships match the design.

Keep schema-change scripts in version control using the project's database-script conventions. This makes changes reproducible across development, test, and production environments.

## 3. Scaffold the Database into the Application

Use Visual Studio's **Package Manager Console** to generate the EF Core context and entity models from the updated database. Select the intended default project and startup project before running the command.

The project needs the SQL Server provider and the EF Core design-time tooling, including `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Design`, and `Microsoft.EntityFrameworkCore.Tools`, with versions compatible with the project's EF Core version.

### Example Command

```powershell
Scaffold-DbContext "Your_Connection_String" Microsoft.EntityFrameworkCore.SqlServer -ContextDir Data\DatabaseContext -OutputDir Models\{YOUR_DB_NAME}db -DataAnnotations -Force -NoOnConfiguring
```

Replace `Your_Connection_String` with the actual connection string and `{YOUR_DB_NAME}` with the database's folder name. Keep the command on one line. Follow the project's established context name, paths, namespaces, and scaffold options when regenerating existing models.

Where configuration is available to the design-time tools, reference a configured connection string instead of placing its value in the command:

```powershell
Scaffold-DbContext "Name=ConnectionStrings:ApplicationDatabase" Microsoft.EntityFrameworkCore.SqlServer -ContextDir Data\DatabaseContext -OutputDir Models\Exampledb -DataAnnotations -Force -NoOnConfiguring
```

Replace `ApplicationDatabase` with the project's connection-string configuration key and `Exampledb` with the intended output folder.

### Command Options

| Option | Purpose |
| --- | --- |
| `Microsoft.EntityFrameworkCore.SqlServer` | Uses the SQL Server provider. |
| `-ContextDir Data\DatabaseContext` | Places the generated database context in this project-relative directory. |
| `-OutputDir Models\{YOUR_DB_NAME}db` | Places generated entity models in this project-relative directory. |
| `-DataAnnotations` | Uses attributes where supported; remaining mappings are generated with the Fluent API. |
| `-Force` | Overwrites existing generated files with matching names. |
| `-NoOnConfiguring` | Omits the generated `OnConfiguring` method. Configure the context through application dependency injection. |

Use `-Context YourContextName` when needed to preserve an established context name. If the project intentionally scaffolds only selected tables or schemas, preserve that selection on subsequent runs. Narrowing the selection while overwriting an existing context can remove mappings that the application still needs.

## 4. Keep Generated Code Regeneratable

- Treat scaffolded entity models and the generated context as generated files.
- Put custom behavior in separate partial-class files, supported partial methods, services, or other appropriate handwritten files.
- Keep custom files separate from generated files so `-Force` does not overwrite them.
- Review generated changes after every scaffold, including unexpected changes unrelated to the intended schema update.
- Check for obsolete generated files after table removals or renames; overwriting generated files does not automatically clean up every old file.
- Keep connection strings in the project's configuration system. `-NoOnConfiguring` does not configure the application's database connection for you.

When combined with [Feature-Based Design](../architecture/feature-based-design.md), the context and scaffolded models remain outside feature folders. Features own their contracts, DTOs, and services, and use the shared context and database models.

## 5. Verify and Document the Change

After scaffolding:

1. Review the generated keys, relationships, property types, and nullability against the database design.
2. Build the application and resolve affected references or DTO mappings.
3. Verify the affected read and write behavior against a suitable development or test database.
4. Update the owning feature's README with relevant schema, behavior, and dependency changes.
5. Retain the SQL script and code changes together in the project's change history.

For later schema changes, repeat the same workflow: update the design, apply reviewed SQL, regenerate models, and verify the application. Use reviewed SQL scripts as the schema-change mechanism for projects adopting this section.

## References

- [EF Core reverse engineering](https://learn.microsoft.com/en-us/ef/core/managing-schemas/scaffolding/)
- [EF Core Package Manager Console tools](https://learn.microsoft.com/en-us/ef/core/cli/powershell)
