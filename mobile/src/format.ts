export function formatDate(value?: string | null) {
  if (!value) {
    return 'devam ediyor';
  }

  const [year, month, day] = value.split('-');
  if (!year || !month || !day) {
    return value;
  }

  return `${day}.${month}.${year}`;
}

export function formatNumber(value: number) {
  return value.toLocaleString('tr-TR');
}
