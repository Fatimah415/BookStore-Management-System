// ── API service layer ────────────────────────────────────────────────────────
// All communication with the .NET backend lives here so the UI components stay
// free of fetch/URL details. The base URL can be overridden with a Vite env var
// (VITE_API_URL) but defaults to the local API pinned in launchSettings.json.

const BASE_URL = import.meta.env.VITE_API_URL ?? "http://localhost:5080/api";
const BOOKS_URL = `${BASE_URL}/books`;

// Small helper: throw a readable Error for non-2xx responses so callers can
// surface a message to the user instead of silently ignoring failures.
async function handle(response) {
  if (response.ok) {
    // 204 No Content has an empty body — return null instead of parsing.
    return response.status === 204 ? null : response.json();
  }

  let message = `Request failed (${response.status})`;
  try {
    const body = await response.json();
    // ASP.NET returns { message } for 404 and { errors } for validation.
    if (body.message) message = body.message;
    else if (body.errors) message = Object.values(body.errors).flat().join(" ");
  } catch {
    // Body was not JSON — keep the generic message.
  }
  throw new Error(message);
}

export const booksApi = {
  getAll: () => fetch(BOOKS_URL).then(handle),

  getById: (id) => fetch(`${BOOKS_URL}/${id}`).then(handle),

  create: (book) =>
    fetch(BOOKS_URL, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(book),
    }).then(handle),

  update: (id, book) =>
    fetch(`${BOOKS_URL}/${id}`, {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ ...book, id }),
    }).then(handle),

  remove: (id) =>
    fetch(`${BOOKS_URL}/${id}`, { method: "DELETE" }).then(handle),
};
