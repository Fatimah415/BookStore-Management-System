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

  function handleSubmit(e) {
    e.preventDefault();

    // Light client-side validation to match the API's rules and give the user
    // instant feedback before a round-trip.
    if (!form.title.trim() || !form.author.trim() || !form.genre.trim()) {
      setError("Title, Author, and Genre are required.");
      return;
    }
    const price = Number(form.price);
    if (Number.isNaN(price) || price <= 0) {
      setError("Price must be a number greater than 0.");
      return;
    }

    setError("");
    onSubmit({ ...form, price });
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
