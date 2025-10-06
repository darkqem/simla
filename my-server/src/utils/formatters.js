function formatDate(dateString) {
  if (!dateString) return '';
  const date = new Date(dateString);
  return date.toLocaleString('ru-RU', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  });
}

function getDriverFio(driver) {
  if (!driver) return 'Неизвестно';
  return `${driver.last_name} ${driver.first_name} ${driver.middle_name || ''}`.trim();
}

function getTripPassengerNames(passengers) {
  if (!passengers || !passengers.length) return 'Нет пассажиров';
  return passengers.map(p => p.full_name || 'Неизвестно').join(', ');
}

module.exports = {
  formatDate,
  getDriverFio,
  getTripPassengerNames
}; 