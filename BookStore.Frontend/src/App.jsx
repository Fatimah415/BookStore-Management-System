import { useState, useEffect, useCallback } from "react";
import { booksApi } from "./api/api";
import BookForm from "./components/BookForm";
import "./App.css";

export default function App() {
  const [books, setBooks] = useState([]);
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [editing, setEditing] = useState(null);   // book being edited, or null
  const [selected, setSelected] = useState(null);  // book shown in detail modal
  const [feedback, setFeedback] = useState(null);   // { type, text }
  const [formKey, setFormKey] = useState(0);        // bump to remount/clear the form

  // ── Load all books from the API ─────────────────────────────────────────────
  const loadBooks = useCallback(async () => {
    setLoading(true);
    try {
      const data = await booksApi.getAll();
      setBooks(data);
    } catch (err) {
      setFeedback({ type: "error", text: `Could not load books: ${err.message}` });
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadBooks();
  }, [loadBooks]);

  function notify(type, text) {
    setFeedback({ type, text });
    // Auto-clear success toasts after a few seconds.
    if (type === "success") setTimeout(() => setFeedback(null), 3000);
  }

  // ── Create or Update ────────────────────────────────────────────────────────
  async function handleSubmit(book) {
    setSubmitting(true);
    try {
      if (editing) {
        await booksApi.update(editing.id, book);
        notify("success", `Updated "${book.title}".`);
      } else {
        const created = await booksApi.create(book);
        notify("success", `Added "${created.title}".`);
      }
      setEditing(null);
      setFormKey((k) => k + 1); // remount BookForm so its fields reset
      await loadBooks();
    } catch (err) {
      notify("error", err.message);
    } finally {
      setSubmitting(false);
    }
  }

  // ── View details (fetch single record by id) ────────────────────────────────
  async function handleView(id) {
    try {
      const book = await booksApi.getById(id);
      setSelected(book);
    } catch (err) {
      notify("error", err.message);
    }
  }

  // ── Delete ──────────────────────────────────────────────────────────────────
  async function handleDelete(book) {
    if (!window.confirm(`Delete "${book.title}"? This cannot be undone.`)) return;
    try {
      await booksApi.remove(book.id);
      notify("success", `Deleted "${book.title}".`);
      await loadBooks();
    } catch (err) {
      notify("error", err.message);
    }
  }

  return (
    <div className="page">
      <header className="page-header">
        <h1>📚 BookStore Management</h1>
        <p>A full-stack .NET + React CRUD prototype</p>
      </header>

      {feedback && (
        <div className={`banner ${feedback.type}`} role="status">
          {feedback.text}
          <button className="banner-close" onClick={() => setFeedback(null)}>×</button>
        </div>
      )}

      <main className="layout">
        {/* ── Left: the list of books ─────────────────────────────────────── */}
        <section className="panel">
          <div className="panel-head">
            <h2>All Books</h2>
            <button className="btn" onClick={loadBooks} disabled={loading}>
              ↻ Refresh
            </button>
          </div>

          {loading ? (
            <p className="muted">Loading books…</p>
          ) : books.length === 0 ? (
            <p className="muted">No books yet. Add your first one on the right →</p>
          ) : (
            <table className="books-table">
              <thead>
                <tr>
                  <th>Title</th>
                  <th>Author</th>
                  <th>Genre</th>
                  <th className="right">Price</th>
                  <th className="right">Actions</th>
                </tr>
              </thead>
              <tbody>
                {books.map((book) => (
                  <tr key={book.id}>
                    <td className="link" onClick={() => handleView(book.id)}>{book.title}</td>
                    <td>{book.author}</td>
                    <td>{book.genre}</td>
                    <td className="right">${Number(book.price).toFixed(2)}</td>
                    <td className="right actions">
                      <button className="btn small" onClick={() => handleView(book.id)}>View</button>
                      <button className="btn small" onClick={() => { setEditing(book); setSelected(null); }}>Edit</button>
                      <button className="btn small danger" onClick={() => handleDelete(book)}>Delete</button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </section>

        {/* ── Right: create / edit form ───────────────────────────────────── */}
        <aside className="panel">
          <BookForm
            key={formKey}
            initialBook={editing}
            onSubmit={handleSubmit}
            onCancel={() => setEditing(null)}
            submitting={submitting}
          />
        </aside>
      </main>

      {/* ── Detail modal ─────────────────────────────────────────────────── */}
      {selected && (
        <div className="modal-backdrop" onClick={() => setSelected(null)}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <h2>{selected.title}</h2>
            <dl>
              <dt>ID</dt><dd>{selected.id}</dd>
              <dt>Author</dt><dd>{selected.author}</dd>
              <dt>Genre</dt><dd>{selected.genre}</dd>
              <dt>Price</dt><dd>${Number(selected.price).toFixed(2)}</dd>
            </dl>
            <div className="form-actions">
              <button className="btn primary" onClick={() => { setEditing(selected); setSelected(null); }}>Edit</button>
              <button className="btn" onClick={() => setSelected(null)}>Close</button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
