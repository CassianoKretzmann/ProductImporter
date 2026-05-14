const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5059';

function buildQueryString(filters) {
  const params = new URLSearchParams();

  Object.entries(filters).forEach(([key, value]) => {
    if (value === '' || value === null || value === undefined) {
      return;
    }

    params.set(key, String(value));
  });

  return params.toString();
}

export async function fetchProducts(filters) {
  const query = buildQueryString(filters);
  const response = await fetch(`${API_BASE_URL}/api/product${query ? `?${query}` : ''}`);

  if (!response.ok) {
    throw new Error('Unable to load products from the API.');
  }

  return response.json();
}

export function uploadProducts(file, onProgress) {
  return new Promise((resolve, reject) => {
    const formData = new FormData();
    formData.append('file', file);

    const request = new XMLHttpRequest();
    request.open('POST', `${API_BASE_URL}/api/product/import`);

    request.upload.addEventListener('progress', (event) => {
      if (!event.lengthComputable) {
        onProgress?.(null);
        return;
      }

      const percent = Math.round((event.loaded / event.total) * 100);
      onProgress?.(percent);
    });

    request.addEventListener('load', () => {
      try {
        const data = JSON.parse(request.responseText);

        if (request.status >= 200 && request.status < 300) {
          resolve(data);
          return;
        }

        reject(new Error(data.error ?? data.message ?? 'Upload failed.'));
      } catch {
        reject(new Error('Upload failed.'));
      }
    });

    request.addEventListener('error', () => {
      reject(new Error('Unable to reach the API.'));
    });

    request.send(formData);
  });
}
