import { execFileSync } from 'node:child_process'
import { randomBytes } from 'node:crypto'
import { mkdtempSync, readFileSync, rmdirSync, rmSync } from 'node:fs'
import { Agent } from 'node:https'
import { tmpdir } from 'node:os'
import path from 'node:path'
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

// Use Kestrel's development certificate for both HTTPS and proxy verification.
function developmentServer() {
  const dir = mkdtempSync(path.join(tmpdir(), 'vite-https-'))
  const certificate = path.join(dir, 'localhost.pem')
  const privateKey = path.join(dir, 'localhost.key')
  const passphrase = randomBytes(32).toString('hex')
  try {
    execFileSync('dotnet', ['dev-certs', 'https', '--format', 'PEM',
      '--export-path', certificate, '--password', passphrase])
    const cert = readFileSync(certificate)
    const api = {
      target: 'https://localhost:7176',
      agent: new Agent({ ca: cert }),
    }

    return {
      host: 'localhost',
      port: 65291,
      strictPort: true,
      cors: false,
      https: { cert, key: readFileSync(privateKey), passphrase },
      proxy: {
        '/api/': api,
        '/signin-oidc': api,
        '/weatherforecast': api,
      },
    }
  } finally {
    rmSync(privateKey, { force: true })
    rmSync(certificate, { force: true })
    rmdirSync(dir)
  }
}

export default defineConfig(({ command }) => ({
  plugins: [react(), tailwindcss()],
  resolve: {
    alias: {
      '@': path.resolve(import.meta.dirname, './src'),
    },
  },
  server: command === 'serve' ? developmentServer() : undefined,
}))
