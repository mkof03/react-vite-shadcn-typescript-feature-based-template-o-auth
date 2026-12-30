import assert from "node:assert/strict"
import { test } from "node:test"
import { createApiFetch, getSession } from "../src/features/auth/api/session.ts"

test("session requests bypass caches and reject unexpected responses", async t => {
  t.mock.method(globalThis, "fetch", async (path, init) => {
    assert.equal(path, "/api/auth/session")
    assert.equal(init.cache, "no-store")
    assert.equal(init.mode, "same-origin")
    return Response.json({ user: { name: "Untrusted" } })
  })
  await assert.rejects(getSession(new AbortController().signal), { name: "ZodError" })
})

test("API requests stay same-origin and only writes include the CSRF header", async t => {
  const fetch = t.mock.method(globalThis, "fetch", async () => new Response())
  const api = createApiFetch("test-token", assert.fail)
  for (const method of ["GET", "HEAD", "POST", "put", "DELETE", "PATCH"]) {
    await api("/api/example", { method, mode: "cors", redirect: "follow" })
    const [, init] = fetch.mock.calls.at(-1).arguments
    assert.equal(init.mode, "same-origin")
    assert.equal(init.credentials, "same-origin")
    assert.equal(init.redirect, "error")
    assert.equal(init.headers.get("X-CSRF-TOKEN"), ["GET", "HEAD"].includes(method) ? null : "test-token")
  }
})

test("401 refreshes the session without replaying the request", async t => {
  const fetch = t.mock.method(globalThis, "fetch", async () => new Response(null, { status: 401 }))
  const refresh = t.mock.fn()
  const response = await createApiFetch("test-token", refresh)("/api/example", { method: "POST" })
  assert.equal(response.status, 401)
  assert.equal(refresh.mock.callCount(), 1)
  assert.equal(fetch.mock.callCount(), 1)
})
