import { useState, useEffect } from "react";

// ── BookForm ──────────────────────────────────────────────────────────────────
// A single form used for BOTH creating and editing a book. When `initialBook`
// is provided the form pre-fills for editing; otherwise it starts blank for a
// new record. On submit it hands a plain book object back to the parent, which
// decides whether to POST (create) or PUT (update).

const EMPTY = { title: "", author: "", genre: "", price: "" };

export default function BookForm({ initialBook, onSubmit, onCancel, submitting }) {
  const [form, setForm] = useState(EMPTY);
  const [error, setError] = useState("");

  // Re-sync the form whenever the book being edited changes.
  useEffect(() => {
    setForm(initialBook ? { ...initialBook } : EMPTY);
    setError("");
  }, [initialBook]);

  const isEditing = Boolean(initialBook);

  function handleChange(e) {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
  }

  // These patterns mirror the API's [RegularExpression] rules exactly, so the
  // UI rejects the same input the server would — the user finds out instantly
  // instead of after a failed round-trip.
  const AUTHOR_PATTERN = /^[A-Za-z .,'&-]+$/; // letters + name punctuation, no digits
  const GENRE_PATTERN = /^[A-Za-z /-]+$/;      // letters, spaces, - and /, no digits

  function handleSubmit(e) {
    e.preventDefault();

    const title = form.title.trim();
    const author = form.author.trim();
    const genre = form.genre.trim();

    // 1. Presence: none of the text fields may be blank.
    if (!title || !author || !genre) {
      setError("Title, Author, and Genre are required.");
      return;
    }

    // 2. Content: author and genre must not contain numbers or odd symbols.
    //    (Title is intentionally allowed to contain digits — e.g. "1984".)
    if (!AUTHOR_PATTERN.test(author)) {
      setError("Author may only contain letters and the characters . , ' & - (no numbers).");
      return;
    }
    if (!GENRE_PATTERN.test(genre)) {
      setError("Genre may only contain letters, spaces, - and / (no numbers).");
      return;
    }

    // 3. Price must be a real number greater than 0.
    const price = Number(form.price);
    if (Number.isNaN(price) || price <= 0) {
      setError("Price must be a number greater than 0.");
      return;
    }

    setError("");
    onSubmit({ title, author, genre, price });
  }

  return (
    <form className="book-form" onSubmit={handleSubmit} autoComplete="off">
      <h2>{isEditing ? `Edit Book #${initialBook.id}` : "Add a New Book"}</h2>

      <label>
        Title
        <input name="title" autoComplete="off" value={form.title} onChange={handleChange} placeholder="e.g. Clean Code" />
      </label>

      <label>
        Author
        <input name="author" autoComplete="off" value={form.author} onChange={handleChange} placeholder="e.g. Robert C. Martin" />
      </label>

      <label>
        Genre
        <input name="genre" autoComplete="off" value={form.genre} onChange={handleChange} placeholder="e.g. Software Engineering" />
      </label>

      <label>
        Price ($)
        <input name="price" type="number" step="0.01" min="0" autoComplete="off" value={form.price} onChange={handleChange} placeholder="e.g. 35.99" />
      </label>

      {error && <p className="form-error">{error}</p>}

      <div className="form-actions">
        <button type="submit" className="btn primary" disabled={submitting}>
          {submitting ? "Saving…" : isEditing ? "Update Book" : "Create Book"}
        </button>
        {isEditing && (
          <button type="button" className="btn" onClick={onCancel} disabled={submitting}>
            Cancel
          </button>
        )}
      </div>
    </form>
  );
}
