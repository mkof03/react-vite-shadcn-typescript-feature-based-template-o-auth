---
name: General Project Design Guide
description: Reusable design guidance for inclusive digital products across audiences, platforms, and projects.
---

# Design Guide

## Overview

### Purpose and scope

This document provides a shared design baseline for websites, applications, internal tools, dashboards, and other digital products. Design for the general population: people with different abilities, ages, languages, experience levels, devices, and working conditions.

Apply the principles across projects. Adapt the visual identity, information density, platform conventions, and workflows to each product. A reporting tool, public website, and mobile application should share standards for clarity and usability without having identical layouts.

The guidance applies across projects without prescribing a particular brand, technology stack, authentication provider, or component library. Numerical examples are starting points to adapt to the audience, platform, and task.

The document defines design intent, not an accessibility certification or a verification of deployed behavior. It does not change application functionality or permissions by itself.

### Principles

1. **Make the next step clear.** Users should understand where they are, what they can do, and what happens after an action.
2. **Reduce avoidable effort.** Favor recognition over recall, useful defaults, and progressive disclosure.
3. **Keep people in control.** Preserve input, expose progress, allow cancellation when supported, and make recovery straightforward.
4. **Design for varied abilities.** Support keyboard input, assistive technology, readable content, zoom, touch, and reduced motion.
5. **Use consistent patterns.** Equivalent actions should have equivalent names, positions, and behavior.
6. **Match the task.** Information density and visual expression should support the user's purpose.
7. **Be honest about state.** Clearly distinguish loading, empty, unavailable, failed, saved, and completed states.
8. **Make visual choices purposeful.** Typography, spacing, color, imagery, and motion should clarify meaning and establish an appropriate identity.

### Adaptation by surface

| Surface | Primary design objective | Typical emphasis |
| --- | --- | --- |
| Operational application | Complete a task correctly and efficiently | Stable navigation, clear controls, useful density |
| Public or marketing website | Understand an offering and decide what to do | Strong hierarchy, credible content, relevant imagery |
| Documentation or article | Find and understand information | Reading rhythm, examples, headings, navigation |
| Dashboard or report | Interpret results and investigate | Definitions, comparisons, filters, data quality |
| Creative or media experience | Engage with the work | Artifact visibility, restrained controls, appropriate pacing |
| Native application | Complete tasks within platform expectations | Native navigation, input behavior, accessibility APIs |

## Colors

### Shared baseline

Use semantic color roles so components remain consistent across themes and brands.

| Role | Purpose |
| --- | --- |
| Background / foreground | Main page and default text |
| Surface / surface foreground | Cards, panels, menus, and dialogs |
| Primary / primary foreground | Principal actions and selected emphasis |
| Secondary | Supporting actions and subordinate surfaces |
| Muted / muted foreground | Supporting regions and secondary text |
| Accent | Contextual emphasis and interaction states |
| Border / input | Structure and control boundaries |
| Focus | Keyboard focus indication |
| Success / warning / error / information | Meaningful status feedback |
| Chart series | Data categories or ordered quantities |

Use the project's established tokens. Introduce a new token only when an existing role cannot express the intended meaning. Avoid scattering literal color values throughout components.

Status needs a text label, icon, pattern, or another non-color cue. A red outline alone does not explain a form error. Selected items need a clear indication beyond a subtle hue change.

Choose text and background pairs together. Check normal, hover, selected, focused, disabled, and error states in every supported theme. Opacity, overlays, and imagery can change the effective contrast.

Support user theme preferences when themes are part of the product. Maintain semantic meaning in each theme; dark mode should be deliberately composed rather than mechanically inverted.

## Typography

### Shared baseline

Choose legible fonts with suitable language coverage, clear character shapes, available weights, and reliable fallbacks. Typography should establish hierarchy without requiring every section to become a large heading.

The following are starting points for a new web project, not mandatory replacements for existing scales:

| Role | Suggested starting size | Typical use |
| --- | --- | --- |
| Display | 36–56 px, responsive | Short introductory statements |
| Page title | 28–36 px | Main page identity |
| Section heading | 20–24 px | Major content groups |
| Subheading | 16–20 px | Local group labels |
| Body | 16 px | Reading, explanations, general content |
| Compact body / label | 14 px | Toolbars, table cells, short metadata |
| Supporting caption | 12–14 px | Limited secondary context |

Use relative units and allow text enlargement. Start body line height around 1.5; adjust for the typeface and content. Keep long reading passages approximately 60–75 characters wide where practical. Dense tables need their own layout rather than a prose width limit.

- Use semantic heading levels to describe the document structure; control visual size separately.
- Use sentence case for most interface labels. Avoid long uppercase passages.
- Reserve bold for meaning and hierarchy.
- Use tabular numerals for aligned numerical comparisons when the font supports them.
- Keep essential instructions comfortably readable; do not shrink them to resolve layout problems.
- Allow labels and translated content to wrap. Expose full values when truncation is necessary.

## Layout

### Information architecture

Organize content around user tasks and recognizable concepts. Start each screen with a clear title and sufficient context. Put frequent actions where users can find them without searching through unrelated content.

Use progressive disclosure for advanced options. Keep information needed to decide or complete the main action visible. Show relevant summaries before asking users to commit consequential changes.

Navigation labels should describe destinations; action labels should describe results. Maintain a visible current location. Use breadcrumbs when a meaningful hierarchy benefits from them.

### Spacing and density

Use a small, documented spacing scale. A practical starting scale is 4, 8, 12, 16, 24, 32, 48, and 64 px. Adapt it to the platform and existing system.

Keep related items closer than unrelated items. Use consistent control alignment, section spacing, and horizontal edges. Add structure through grouping and whitespace before adding another border or container.

Allow compact density for experienced users and data-heavy tasks, provided reading, focus, and interaction remain comfortable. A general-audience page will often need larger text, more explanation, and more generous spacing.

### Responsive behavior

- Design for available content space, including sidebars and split panes.
- Start with a usable narrow layout. Add columns only when the content fits comfortably.
- Choose breakpoints when the composition needs them rather than for named devices alone.
- Keep the main action reachable when toolbars wrap or navigation collapses.
- Avoid page-wide horizontal scrolling. Wide tables, code, and similar content may have an explicit local scroll region.
- Let dialogs fit the viewport and give long content a reachable scroll area.
- Account for on-screen keyboards, safe areas, touch, portrait and landscape layouts where relevant.
- Keep focused controls and error messages visible around sticky headers, banners, and footers.
- Test long names, large numbers, translated labels, text zoom, and browser zoom.

## Elevation & Depth

### Shared baseline

Use surfaces, borders, and shadows to clarify grouping and stacking. Establish a small elevation vocabulary: page, contained region, floating menu, modal dialog, and urgent notification.

Use shadows consistently and sparingly. Hover elevation should indicate interaction rather than decorate a static container. Ensure focus remains visible against elevated surfaces.

Manage overlay stacking centrally where possible. A tooltip should not obscure a dialog's critical controls, and a notification should not block the action it describes. Modal backdrops should make the active context clear while retaining readable dialog content.

### Motion

Motion should communicate cause, state, or continuity. Use short transitions for interaction feedback and measured transitions for larger changes. Suggested starting durations are 120–200 ms for small state changes and 180–300 ms for panels; these are adjustable defaults.

Respect reduced-motion preferences. Remove nonessential movement, avoid flashing, and never require an animation to finish before essential controls become usable. Avoid animating large layouts or every row of a dense table.

## Shapes

### Shared baseline

Use a coherent radius scale and consistent border weight. Distinguish container shape, control shape, and status badges without creating a separate visual language for every feature.

Use icons consistently in size, stroke, alignment, and meaning. Icons support recognition; ambiguous actions still need labels. Decorative imagery should not add noise to assistive technology. Meaningful imagery needs appropriate alternatives.

Choose imagery that accurately supports the product and audience. Avoid fabricated screenshots, unsupported trust marks, and decorative imagery that crowds out useful content.

## Components

### Shared component policy

Reuse established primitives and patterns before creating alternatives. A shared component should define appearance, semantics, keyboard behavior, states, and an understandable API. Prefer native HTML behavior where it meets the need.

For new components, consider default, hover, focus, active, selected, disabled, loading, empty, error, success, and read-only states as applicable. Every component does not need every state.

### Buttons and links

- Use buttons for actions and links for navigation. Preserve link behaviors such as opening a destination in a new tab.
- Give the main task a clear primary action; keep secondary and tertiary actions visually subordinate.
- Use specific labels such as “Save changes,” “Download report,” or “Delete schedule.”
- Reserve destructive treatment for actions with destructive consequences.
- Keep pending feedback visible and prevent unintended duplicate submissions.
- Explain why an essential action is unavailable and how to enable it.
- Give icon-only controls accessible names. Tooltips may supplement those names.

### Forms and validation

- Give each field a persistent label; placeholders are supplementary examples.
- Mark optional or required input consistently and explain expected formats before entry.
- Group related fields and use appropriate input types and autocomplete behavior.
- Validate when it helps users correct input without interrupting typing unnecessarily.
- Identify errors in text, associate messages with their controls, and preserve entered data.
- For long forms, provide an error summary that links to affected fields.
- Distinguish read-only information from disabled controls.
- Use review steps for complex or consequential submissions when they reduce errors.
- Preserve recoverable work across transient failures where practical.

### Navigation and search

Show the current destination and keep navigation order stable. On narrow screens, provide an obvious way to open and close navigation and restore focus appropriately.

Search should have a discoverable entry point, a clear query, understandable results, and distinct loading, no-results, and failure states. Support keyboard traversal. Explain whether search covers destinations, records, or both. Do not expose unauthorized results through suggestions or metadata.

### Cards and lists

Use cards for meaningful groups with their own context. Use lists for repeated items that primarily need scanning. Avoid unnecessary nesting of containers.

Give each group a clear heading where needed. A whole-card link must not conflict with nested interactive controls. Keep repeated actions and metadata aligned consistently.

### Tables and data-heavy views

- Use semantic tables for genuinely tabular relationships.
- Keep headers clear, indicate units, and align comparable numeric values consistently.
- Make sorting discoverable and expose the current sort direction.
- Show active filters and provide a predictable reset action.
- Distinguish no data from no matching results.
- Give selection checkboxes accessible names and clarify whether bulk actions affect the current page or all matching records.
- Preserve relevant filters and position after row actions when practical.
- On narrow screens, choose local scrolling, column prioritization, or an alternative view based on the task.
- Keep virtualization compatible with required keyboard and assistive-technology behavior.

### Dialogs, drawers, and menus

Use dialogs for focused tasks or decisions that need the user's attention. Prefer a page when the workflow requires substantial navigation or complex long-form work.

Provide an accessible title, appropriate initial focus, modal focus containment where required, a clear close path, and focus restoration. Support Escape where appropriate. Explain unsaved-work consequences before discarding meaningful input. Do not nest dialogs without a strong task requirement.

Menus are for actions; select controls are for choosing a value. Match their keyboard behavior to the control's semantics.

### Feedback and asynchronous work

| State | Expected experience |
| --- | --- |
| Initial loading | Stable layout, understandable status, no misleading empty state |
| Refreshing | Existing information remains available when appropriate; refresh is indicated |
| No data yet | Explain what belongs here and provide the next action |
| No matching results | Show relevant filters or query and a recovery action |
| Saving | Show pending state and protect against accidental duplicate work |
| Success | Confirm the completed result at an appropriate level of prominence |
| Failure | Explain what failed, whether work was preserved, and what can happen next |
| Permission denied | Explain unavailable access without exposing restricted information |
| Connection interrupted | Indicate stale or disconnected state and provide recovery when supported |
| Partial result | Identify what succeeded and what still needs attention |

Use inline feedback for local conditions and page-level feedback for conditions affecting the whole view. Toasts can confirm short-lived events; essential errors need a persistent place. Announce asynchronous changes appropriately without repeatedly interrupting assistive technology.

For long operations, show meaningful progress when available. Do not invent percentages. Offer cancellation only when it has a real supported effect.

### Charts and reports

State what is measured, the unit, timeframe, and relevant comparison. Distinguish a zero value from a missing value. Use consistent scales and explain filtering or aggregation that affects interpretation.

Do not rely on color alone for series identification. Provide readable labels and an accessible summary or data alternative. Important values should remain available without precise pointer hovering. Use tables when exact comparison is the main task.

### Uploads and downloads

Explain supported formats and limits before selection. Provide an accessible file-picker alternative to dragging. Show file names, progress, validation failures, and clear retry or removal actions.

Label downloads by their contents and format. Tell users when generation is pending and when a file is ready. Describe overwrite or replacement consequences before they occur.

### Inclusive interaction and localization

Provide logical keyboard order, visible focus, meaningful control names, semantic landmarks, and understandable instructions. Do not make essential actions depend solely on hovering, dragging, color perception, gesture precision, or a timed response.

Use comfortable touch targets and enough separation to reduce accidental activation. A 44 × 44 CSS px interaction area is a useful general starting point for touch-heavy interfaces, not a claim that existing controls already meet it. Compact layouts still need deliberate target sizing and spacing.

Support text enlargement, reflow, screen readers, and reduced motion. Test with realistic content and users where feasible. Apply the accessibility requirements relevant to the product and verify the completed experience; a component library alone does not establish conformance.

Use plain language, define unfamiliar terms, and avoid assuming technical knowledge. Format dates, numbers, currencies, and plural forms for the intended locale. Make timezone and currency explicit when ambiguity matters. Allow text expansion and right-to-left layout when supported languages require them.

### Performance and trust

Prioritize responsive input and timely feedback. Avoid layout shifts, unnecessarily large assets, and loading unrelated functionality before the user needs it. Use pagination, incremental loading, or virtualization when the content volume justifies it.

Explain consequential actions and show enough detail to confirm the affected item or scope. Prefer undo for recoverable actions when supported; use confirmation when it meaningfully prevents costly mistakes. Keep sensitive data out of unnecessary previews, notifications, and diagnostic messages.

## Do's and Don'ts

### Do

- **Do** begin with the user's task, audience, environment, and constraints.
- **Do** preserve an established identity during routine additions and refinements.
- **Do** use the product's existing tokens, components, and platform conventions.
- **Do** make actions, status, consequences, and recovery understandable.
- **Do** account for narrow screens, keyboard access, long content, and supported themes.
- **Do** distinguish proposed design guidance from verified current behavior.
- **Do** adapt defaults to the audience, platform, and task while preserving the shared principles.

### Don't

- **Don't** assume all users have the same abilities, knowledge, screen size, or connection quality.
- **Don't** hide essential instructions in tooltips, color differences, or transient notifications.
- **Don't** add decorative containers, animation, or imagery that obscures the task.
- **Don't** replace shared patterns with feature-specific copies without a clear reason.
- **Don't** lose user input or silently imply that a failed action succeeded.
- **Don't** claim accessibility, usability, or performance verification without evidence.
- **Don't** treat one project's brand, framework, authentication model, or layout as universal.

### Review before delivery

Use the following checks in proportion to the change:

1. **Task:** Can someone identify the purpose, main action, and expected result?
2. **Structure:** Are headings, grouping, navigation, and action priority coherent?
3. **States:** Are applicable loading, empty, error, success, and unavailable states covered?
4. **Interaction:** Can the flow be completed with the supported input methods?
5. **Accessibility:** Are labels, focus, reading order, contrast, zoom, and announcements checked?
6. **Responsiveness:** Does content remain usable at narrow and wide widths with realistic data?
7. **Consistency:** Does the change reuse the established tokens and component behavior?
8. **Trust:** Are consequences, permissions, data freshness, and recovery clear?
9. **Performance:** Does the interface respond promptly without avoidable layout shifts?
10. **Evidence:** Were affected flows actually checked, and are remaining limits stated accurately?

For visual changes, inspect representative narrow and wide layouts and supported themes. For behavioral changes, exercise the affected task and its failure or recovery path. Documentation-only updates do not require an application build.

### Maintaining and reusing this guide

Keep this guide independent of any single product. Document brand choices, implemented tokens, component APIs, and technology constraints separately in each project. Use those project-specific sources to resolve implementation details.

When adopting this guide, identify the audience, primary tasks, supported platforms, accessibility needs, and existing design system. Adjust examples and defaults to that context. Record deliberate exceptions with their reason and scope in the adopting project so future contributors understand the decision.
