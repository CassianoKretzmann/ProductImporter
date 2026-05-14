import { useEffect, useState } from 'react';
import { fetchProducts, uploadProducts } from './api';
import { formatDate, formatMoney } from './utils/formatters';
import { validateFilters } from './utils/validation';

const defaultFilters = {
  name: '',
  minPrice: '',
  maxPrice: '',
  expirationFrom: '',
  expirationTo: '',
  sortBy: 'name',
  order: 'asc',
  page: 1,
  pageSize: 10,
};

const sortableColumns = [
  { key: 'name', label: 'Name' },
  { key: 'price', label: 'Price' },
  { key: 'expiration', label: 'Expiration' },
];

export default function App() {
  const [filters, setFilters] = useState(defaultFilters);
  const [products, setProducts] = useState([]);
  const [total, setTotal] = useState(0);
  const [selectedFile, setSelectedFile] = useState(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isUploading, setIsUploading] = useState(false);
  const [uploadProgress, setUploadProgress] = useState(0);
  const [message, setMessage] = useState('');
  const [error, setError] = useState('');
  const [filterError, setFilterError] = useState('');

  const totalPages = Math.max(1, Math.ceil(total / filters.pageSize));
  const uploadStatus = isUploading
    ? uploadProgress >= 100
      ? 'Processing...'
      : `${uploadProgress}%`
    : 'Ready';

  useEffect(() => {
    let ignore = false;

    async function loadProducts() {
      const validationMessage = validateFilters(filters);

      if (validationMessage) {
        setFilterError(validationMessage);
        setIsLoading(false);
        return;
      }

      setFilterError('');
      setIsLoading(true);
      setError('');

      try {
        const response = await fetchProducts(filters);

        if (ignore) {
          return;
        }

        setProducts(response.items ?? response.Items ?? []);
        setTotal(response.total ?? response.Total ?? 0);
      } catch (loadError) {
        if (!ignore) {
          setError(loadError.message);
        }
      } finally {
        if (!ignore) {
          setIsLoading(false);
        }
      }
    }

    loadProducts();

    return () => {
      ignore = true;
    };
  }, [filters]);

  function updateFilter(key, value) {
    setFilters((current) => ({
      ...current,
      [key]: value,
      page: 1,
    }));
  }

  function toggleSort(column) {
    setFilters((current) => ({
      ...current,
      sortBy: column,
      order: current.sortBy === column && current.order === 'asc' ? 'desc' : 'asc',
      page: 1,
    }));
  }

  async function handleUpload(event) {
    event.preventDefault();

    if (!selectedFile) {
      setError('Select a CSV file to import.');
      return;
    }

    setIsUploading(true);
    setUploadProgress(0);
    setMessage('');
    setError('');

    try {
      const result = await uploadProducts(selectedFile, (progress) => {
        setUploadProgress(progress ?? 100);
      });

      setMessage(result.message ?? 'Import completed successfully.');
      setSelectedFile(null);
      setFilters((current) => ({ ...current, page: 1 }));
    } catch (uploadError) {
      setError(uploadError.message);
    } finally {
      setIsUploading(false);
    }
  }

  return (
    <div className="app-shell">
      <main className="layout">
        <header className="page-header">
          <div>
            <p className="eyebrow">CSV Import</p>
            <h1>Product Importer</h1>
            <p className="page-copy">Upload a CSV file, track progress, and browse imported products.</p>
          </div>
        </header>

        <section className="panel">
          <div className="section-header">
            <h2>Import CSV</h2>
          </div>

          <form className="upload-form" onSubmit={handleUpload}>
            <label className="upload-input">
              <span>CSV File</span>
              <input
                type="file"
                accept=".csv,text/csv"
                onChange={(event) => {
                  setSelectedFile(event.target.files?.[0] ?? null);
                  setMessage('');
                  setError('');
                }}
              />
            </label>

            <button className="primary-button" type="submit" disabled={isUploading}>
              {isUploading ? 'Importing...' : 'Import CSV'}
            </button>

            <div className="progress-panel" aria-live="polite">
              <div className="progress-meta">
                <span>{selectedFile ? selectedFile.name : 'No file selected'}</span>
                <span>{uploadStatus}</span>
              </div>
              <div className="progress-track">
                <div className="progress-value" style={{ width: `${uploadProgress}%` }} />
              </div>
            </div>

            {message ? <p className="feedback success">{message}</p> : null}
            {error ? <p className="feedback error">{error}</p> : null}
          </form>
        </section>

        <section className="panel">
          <div className="section-header">
            <div>
              <h2>Imported Products</h2>
            </div>
            <div className="summary-chip">{total} record(s)</div>
          </div>

          <div className="filters-grid">
            <label>
              <span>Name</span>
              <input
                value={filters.name}
                onChange={(event) => updateFilter('name', event.target.value)}
                placeholder="Search product"
              />
            </label>

            <label>
              <span>Minimum Price</span>
              <input
                type="number"
                min="0"
                max={filters.maxPrice || undefined}
                step="0.01"
                value={filters.minPrice}
                onChange={(event) => updateFilter('minPrice', event.target.value)}
                placeholder="0.00"
              />
            </label>

            <label>
              <span>Maximum Price</span>
              <input
                type="number"
                min={filters.minPrice || '0'}
                step="0.01"
                value={filters.maxPrice}
                onChange={(event) => updateFilter('maxPrice', event.target.value)}
                placeholder="999.99"
              />
            </label>

            <label>
              <span>Expires From</span>
              <input
                type="date"
                max={filters.expirationTo || undefined}
                value={filters.expirationFrom}
                onChange={(event) => updateFilter('expirationFrom', event.target.value)}
              />
            </label>

            <label>
              <span>Expires To</span>
              <input
                type="date"
                min={filters.expirationFrom || undefined}
                value={filters.expirationTo}
                onChange={(event) => updateFilter('expirationTo', event.target.value)}
              />
            </label>

            <label>
              <span>Items Per Page</span>
              <select
                value={filters.pageSize}
                onChange={(event) => updateFilter('pageSize', Number(event.target.value))}
              >
                <option value="10">10</option>
                <option value="25">25</option>
                <option value="50">50</option>
              </select>
            </label>
          </div>

          {filterError ? <p className="feedback error">{filterError}</p> : null}

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  {sortableColumns.map((column) => {
                    const sortIndicator = filters.sortBy === column.key ? ` (${filters.order})` : '';

                    return (
                      <th key={column.key}>
                        <button className="sort-button" type="button" onClick={() => toggleSort(column.key)}>
                          {column.label}
                          {sortIndicator}
                        </button>
                      </th>
                    );
                  })}
                  <th>Currency</th>
                  <th>Exchange Rates</th>
                </tr>
              </thead>
              <tbody>
                {isLoading ? (
                  <tr>
                    <td colSpan="5" className="empty-state">Loading products...</td>
                  </tr>
                ) : products.length === 0 ? (
                  <tr>
                    <td colSpan="5" className="empty-state">No products found for the current filters.</td>
                  </tr>
                ) : (
                  products.map((product) => (
                    <tr key={product.importKey ?? `${product.name}-${product.expiration}`}>
                      <td>{product.name}</td>
                      <td>{formatMoney(product.price, product.currency ?? 'USD')}</td>
                      <td>{formatDate(product.expiration)}</td>
                      <td>{product.currency ?? 'USD'}</td>
                      <td>
                        <div className="rates-list">
                          {(product.exchangeRates ?? []).map((rate) => (
                            <span key={`${product.importKey}-${rate.targetCurrency}`} className="rate-pill">
                              {rate.targetCurrency}: {Number(rate.rate).toFixed(4)}
                            </span>
                          ))}
                        </div>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>

          <div className="pagination">
            <button
              type="button"
              onClick={() => setFilters((current) => ({ ...current, page: Math.max(1, current.page - 1) }))}
              disabled={filters.page === 1 || isLoading}
            >
              Previous
            </button>
            <span>
              Page {filters.page} of {totalPages}
            </span>
            <button
              type="button"
              onClick={() =>
                setFilters((current) => ({ ...current, page: Math.min(totalPages, current.page + 1) }))
              }
              disabled={filters.page >= totalPages || isLoading}
            >
              Next
            </button>
          </div>
        </section>
      </main>
    </div>
  );
}
