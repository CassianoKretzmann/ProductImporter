export function validateFilters(filters) {
  const minPrice = filters.minPrice === '' ? null : Number(filters.minPrice);
  const maxPrice = filters.maxPrice === '' ? null : Number(filters.maxPrice);

  if (minPrice !== null && maxPrice !== null && minPrice > maxPrice) {
    return 'Minimum price cannot be greater than maximum price.';
  }

  if (filters.expirationFrom && filters.expirationTo && filters.expirationFrom > filters.expirationTo) {
    return 'Expires from cannot be after expires to.';
  }

  return '';
}
