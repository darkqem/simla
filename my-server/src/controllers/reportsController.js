const pool = require('../config/db');
const XLSX = require('xlsx');
const PDFDocument = require('pdfkit');
const path = require('path');
const { formatDate, getDriverFio, getTripPassengerNames } = require('../utils/formatters');

const getTripsReport = async (req, res) => {
  const { startDate, endDate, format } = req.query;
  try {
    const result = await pool.query(
      `SELECT * FROM trips WHERE start_datetime >= $1 AND end_datetime <= $2`,
      [startDate, endDate]
    );
    const trips = result.rows;
    const totalCommission = trips.reduce((sum, t) => sum + Number(t.commission || 0), 0);

    const driversRes = await pool.query('SELECT * FROM drivers');
    const drivers = driversRes.rows;

    const tripPassengersRes = await pool.query('SELECT * FROM trip_passengers');
    const tripPassengers = tripPassengersRes.rows;

    const passengersRes = await pool.query('SELECT * FROM passengers');
    const passengers = passengersRes.rows;

    if (format === 'excel') {
      const ws = XLSX.utils.json_to_sheet(trips);
      const cols = [];
      const data = [Object.keys(trips[0] || {})].concat(trips.map(row => Object.values(row)));
      
      for (let i = 0; i < data[0].length; i++) {
        let maxLen = 10;
        for (let j = 0; j < data.length; j++) {
          const cell = data[j][i];
          const len = cell ? cell.toString().length : 0;
          if (len > maxLen) maxLen = len;
        }
        cols.push({ wch: maxLen + 2 });
      }
      ws['!cols'] = cols;

      const numRows = trips.length + 1;
      const commissionColIndex = Object.keys(trips[0] || {}).indexOf('commission');
      const sumLabelCell = XLSX.utils.encode_cell({ c: 0, r: numRows });
      const sumValueCell = XLSX.utils.encode_cell({ c: commissionColIndex, r: numRows });
      ws[sumLabelCell] = { t: 's', v: 'Сумма комиссии' };
      ws[sumValueCell] = { t: 'n', v: totalCommission };

      const colCount = Object.keys(trips[0] || {}).length;
      ws['!ref'] = XLSX.utils.encode_range({
        s: { c: 0, r: 0 },
        e: { c: colCount - 1, r: numRows }
      });

      const wb = XLSX.utils.book_new();
      XLSX.utils.book_append_sheet(wb, ws, 'Trips');
      const buf = XLSX.write(wb, { type: 'buffer', bookType: 'xlsx' });
      res.setHeader('Content-Disposition', 'attachment; filename="trips_report.xlsx"');
      res.type('application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
      res.send(buf);
    } else if (format === 'pdf') {
      const doc = new PDFDocument();
      doc.font(path.join(__dirname, '../../fonts', 'DejaVuSans.ttf'));
      res.setHeader('Content-Disposition', 'attachment; filename="trips_report.pdf"');
      res.type('application/pdf');
      doc.pipe(res);

      doc.fontSize(16).text('Отчёт по поездкам', { lineGap: 8 });
      doc.moveDown(0.5);
      doc.fontSize(12).text(`Период: ${startDate} — ${endDate}`, { lineGap: 6 });
      doc.text(`Сумма комиссии: ${totalCommission} руб.`, { lineGap: 6 });
      doc.moveDown();

      trips.forEach((trip, i) => {
        const driver = drivers.find(d => d.id === trip.driver_id);
        const tripPassengersList = tripPassengers
          .filter(tp => tp.trip_id === trip.id)
          .map(tp => passengers.find(p => p.id === tp.id));

        doc.text(
          `${i + 1}. Код поездки: ${trip.id}
          Водитель: ${getDriverFio(driver)}
          Пассажиры: ${getTripPassengerNames(tripPassengersList)}
          Откуда: ${trip.departure_point}
          Куда: ${trip.arrival_point}
          Комиссия: ${trip.commission} руб.
          Начало: ${formatDate(trip.start_datetime)}
          Конец: ${formatDate(trip.end_datetime)}`,
          { lineGap: 10 }
        );
        doc.moveDown(0.5);
      });

      doc.end();
    } else {
      res.status(400).json({ error: 'Unknown format' });
    }
  } catch (error) {
    console.error('Ошибка формирования отчёта по поездкам:', error);
    if (!res.headersSent) {
      res.status(500).json({ error: 'Ошибка формирования отчёта' });
    }
  }
};

const getRepairsReport = async (req, res) => {
  const { startDate, endDate, format } = req.query;
  try {
    const result = await pool.query(
      `SELECT * FROM repairs WHERE start_date >= $1 AND end_date <= $2`,
      [startDate, endDate]
    );
    const repairs = result.rows;
    const totalSum = repairs.reduce((sum, r) => sum + Number(r.repair_cost || 0), 0);

    const clientsRes = await pool.query('SELECT * FROM clients');
    const clients = clientsRes.rows;
    
    const employeesRes = await pool.query('SELECT * FROM employees');
    const employees = employeesRes.rows;

    if (format === 'pdf') {
      const doc = new PDFDocument();
      doc.font(path.join(__dirname, '../../fonts', 'DejaVuSans.ttf'));
      res.setHeader('Content-Disposition', 'attachment; filename="repairs_report.pdf"');
      res.type('application/pdf');
      doc.pipe(res);

      doc.fontSize(16).text('Отчёт по ремонтам', { lineGap: 8 });
      doc.moveDown(0.5);
      doc.fontSize(12).text(`Период: ${startDate} — ${endDate}`, { lineGap: 6 });
      doc.text(`Сумма ремонтов: ${totalSum} руб.`, { lineGap: 6 });
      doc.moveDown();

      repairs.forEach((repair, i) => {
        const client = clients.find(c => c.id === repair.request_id);
        const mechanic = employees.find(e => e.id === repair.mechanic_id);

        doc.text(
          `${i + 1}. Код ремонта: ${repair.id}
Клиент: ${client ? client.full_name : 'Неизвестно'}
Механик: ${getDriverFio(mechanic)}
Описание: ${repair.work_description}
Стоимость: ${repair.repair_cost} руб.
Дата начала: ${repair.start_date}
Дата окончания: ${repair.end_date}`,
          { lineGap: 10 }
        );
        doc.moveDown(0.5);
      });

      doc.end();
    } else if (format === 'excel') {
      const ws = XLSX.utils.json_to_sheet(repairs);

      const cols = [];
      const data = [Object.keys(repairs[0] || {})].concat(repairs.map(row => Object.values(row)));
      for (let i = 0; i < data[0].length; i++) {
        let maxLen = 10;
        for (let j = 0; j < data.length; j++) {
          const cell = data[j][i];
          const len = cell ? cell.toString().length : 0;
          if (len > maxLen) maxLen = len;
        }
        cols.push({ wch: maxLen + 2 });
      }
      ws['!cols'] = cols;

      const numRows = repairs.length + 1;
      const totalColIndex = Object.keys(repairs[0] || {}).indexOf('repair_cost');
      if (totalColIndex !== -1) {
        const sumLabelCell = XLSX.utils.encode_cell({ c: 0, r: numRows });
        const sumValueCell = XLSX.utils.encode_cell({ c: totalColIndex, r: numRows });
        ws[sumLabelCell] = { t: 's', v: 'Сумма ремонтов' };
        ws[sumValueCell] = { t: 'n', v: totalSum };
        const colCount = Object.keys(repairs[0] || {}).length;
        ws['!ref'] = XLSX.utils.encode_range({
          s: { c: 0, r: 0 },
          e: { c: colCount - 1, r: numRows }
        });
      }

      const wb = XLSX.utils.book_new();
      XLSX.utils.book_append_sheet(wb, ws, 'Repairs');
      const buf = XLSX.write(wb, { type: 'buffer', bookType: 'xlsx' });
      res.setHeader('Content-Disposition', 'attachment; filename="repairs_report.xlsx"');
      res.type('application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
      res.send(buf);
    } else {
      res.status(400).json({ error: 'Unknown format' });
    }
  } catch (error) {
    console.error('Ошибка формирования отчёта по ремонтам:', error);
    if (!res.headersSent) {
      res.status(500).json({ error: 'Ошибка формирования отчёта' });
    }
  }
};

const getTripAct = async (req, res) => {
  const { tripId } = req.params;
  try {
    // Получаем данные о поездке
    const tripResult = await pool.query('SELECT * FROM trips WHERE id = $1', [tripId]);
    const trip = tripResult.rows[0];
    
    if (!trip) {
      return res.status(404).json({ error: 'Поездка не найдена' });
    }

    // Получаем данные водителя
    const driverResult = await pool.query('SELECT * FROM drivers WHERE id = $1', [trip.driver_id]);
    const driver = driverResult.rows[0];

    // Получаем данные сотрудника
    const employeeResult = await pool.query('SELECT * FROM employees WHERE id = $1', [trip.employee_id]);
    const employee = employeeResult.rows[0];

    // Получаем данные автомобиля
    const carResult = await pool.query('SELECT * FROM cars WHERE id = $1', [trip.car_id]);
    const car = carResult.rows[0];

    // Получаем пассажиров поездки
    const passengersResult = await pool.query(
      `SELECT p.* FROM passengers p 
       JOIN trip_passengers tp ON p.id = tp.id 
       WHERE tp.trip_id = $1`, 
      [tripId]
    );
    const passengers = passengersResult.rows;

    // Генерируем PDF акт
    const doc = new PDFDocument();
    doc.font(path.join(__dirname, '../../fonts', 'DejaVuSans.ttf'));
    res.setHeader('Content-Disposition', 'attachment; filename="trip_act.pdf"');
    res.type('application/pdf');
    doc.pipe(res);

    // Заголовок акта
    doc.fontSize(16).text('CarGo', { align: 'center' });
    doc.fontSize(18).text('АКТ О ПОЕЗДКЕ', { align: 'center' });
    doc.moveDown(1);

    // Информация о поездке
    doc.fontSize(14).text(`Номер поездки: ${trip.id}`, { lineGap: 8 });
    doc.text(`Статус: ${trip.trip_status}`, { lineGap: 8 });
    doc.text(`Маршрут: ${trip.departure_point} → ${trip.arrival_point}`, { lineGap: 8 });
    doc.text(`Дата начала: ${formatDate(trip.start_datetime)}`, { lineGap: 8 });
    doc.text(`Дата окончания: ${formatDate(trip.end_datetime)}`, { lineGap: 8 });
    doc.text(`Стоимость: ${trip.trip_cost} руб.`, { lineGap: 8 });
    doc.text(`Комиссия: ${trip.commission} руб.`, { lineGap: 8 });
    doc.moveDown(1);

    // Информация о водителе
    if (driver) {
      doc.fontSize(14).text('ВОДИТЕЛЬ:', { lineGap: 6 });
      doc.text(`ФИО: ${getDriverFio(driver)}`, { lineGap: 6 });
    }

    // Информация о сотруднике
    if (employee) {
      doc.fontSize(14).text('СОТРУДНИК:', { lineGap: 6 });
      doc.text(`ФИО: ${getDriverFio(employee)}`, { lineGap: 6 });
    }

    // Информация об автомобиле
    if (car) {
      doc.fontSize(14).text('АВТОМОБИЛЬ:', { lineGap: 6 });
      doc.text(`Номер: ${car.car_number}`, { lineGap: 6 });
      doc.text(`Количество мест: ${car.seats_count}`, { lineGap: 6 });
    }

    // Список пассажиров
    if (passengers.length > 0) {
      doc.fontSize(14).text('ПАССАЖИРЫ:', { lineGap: 6 });
      passengers.forEach((passenger, index) => {
        doc.text(`${index + 1}. ${passenger.full_name} (тел: ${passenger.phone_number})`, { lineGap: 4 });
      });
    } else {
      doc.fontSize(14).text('ПАССАЖИРЫ: Нет пассажиров', { lineGap: 6 });
    }

    doc.moveDown(2);
    
    // Разделительная линия
    doc.moveTo(50, doc.y).lineTo(550, doc.y).stroke();
    doc.moveDown(1);
    
    // Место для подписей
    doc.fontSize(14).text('ПОДПИСИ И ПЕЧАТИ:', { align: 'center', lineGap: 8 });
    doc.moveDown(1);
    
    // Создаем таблицу для подписей
    const startY = doc.y;
    const lineHeight = 20;
    
    // Подпись водителя (левая сторона)
    doc.fontSize(14).text('Водитель:', 50, startY);
    doc.moveTo(120, startY + 15).lineTo(300, startY + 15).stroke();
    doc.fontSize(14).text('(ФИО, подпись)', 120, startY + 20);
    
    // Подпись сотрудника (правая сторона)
    doc.fontSize(14).text('Сотрудник:', 350, startY);
    doc.moveTo(420, startY + 15).lineTo(550, startY + 15).stroke();
    doc.fontSize(14).text('(ФИО, подпись)', 420, startY + 20);
    
    doc.moveDown(2);
    
    // Место для печати организации
    doc.fontSize(14).text('Печать организации:', 50, doc.y);
    doc.moveTo(200, doc.y + 15).lineTo(550, doc.y + 15).stroke();
    doc.fontSize(14).text('(оттиск печати)', 200, doc.y + 20);
    
    doc.moveDown(2);
    
    // Дата создания акта
    doc.fontSize(14).text(`Дата создания акта: ${new Date().toLocaleString('ru-RU')}`, { align: 'right' });

    doc.end();
  } catch (error) {
    console.error('Ошибка формирования акта о поездке:', error);
    if (!res.headersSent) {
      res.status(500).json({ error: 'Ошибка формирования акта' });
    }
  }
};

const getRepairAct = async (req, res) => {
  const { repairId } = req.params;
  try {
    // Получаем данные о ремонте с информацией о заявке
    const repairResult = await pool.query(`
      SELECT 
        r.id,
        r.request_id,
        r.mechanic_id,
        r.work_description,
        r.repair_cost,
        r.start_date,
        r.end_date,
        req.client_id,
        req.fault_description,
        req.request_creation_date,
        req.employee_id,
        req.request_status,
        req.repair_payment_date,
        req.car_number
      FROM repairs r
      LEFT JOIN requests req ON r.request_id = req.id
      WHERE r.id = $1
    `, [repairId]);
    
    const repair = repairResult.rows[0];
    
    if (!repair) {
      return res.status(404).json({ error: 'Ремонт не найден' });
    }

    // Получаем данные механика
    const mechanicResult = await pool.query('SELECT * FROM employees WHERE id = $1', [repair.mechanic_id]);
    const mechanic = mechanicResult.rows[0];

    // Получаем данные клиента
    const clientResult = await pool.query('SELECT * FROM clients WHERE id = $1', [repair.client_id]);
    const client = clientResult.rows[0];

    // Получаем данные сотрудника
    const employeeResult = await pool.query('SELECT * FROM employees WHERE id = $1', [repair.employee_id]);
    const employee = employeeResult.rows[0];

    // Генерируем PDF акт
    const doc = new PDFDocument();
    doc.font(path.join(__dirname, '../../fonts', 'DejaVuSans.ttf'));
    res.setHeader('Content-Disposition', 'attachment; filename="repair_act.pdf"');
    res.type('application/pdf');
    doc.pipe(res);

    // Заголовок акта
    doc.fontSize(16).text('CarGo', { align: 'center' });
    doc.fontSize(18).text('АКТ О РЕМОНТЕ', { align: 'center' });
    doc.moveDown(1);

    // Информация о ремонте
    doc.fontSize(14).text(`Номер ремонта: ${repair.id}`, { lineGap: 8 });
    doc.text(`Номер заявки: ${repair.request_id}`, { lineGap: 8 });
    doc.text(`Описание работ: ${repair.work_description || 'Не указано'}`, { lineGap: 8 });
    doc.text(`Стоимость ремонта: ${repair.repair_cost} руб.`, { lineGap: 8 });
    doc.text(`Дата начала: ${formatDate(repair.start_date)}`, { lineGap: 8 });
    doc.text(`Дата окончания: ${repair.end_date ? formatDate(repair.end_date) : 'Не завершен'}`, { lineGap: 8 });
    doc.moveDown(1);

    // Информация о заявке
    doc.fontSize(14).text('ИНФОРМАЦИЯ О ЗАЯВКЕ:', { lineGap: 6 });
    doc.text(`Описание неисправности: ${repair.fault_description || 'Не указано'}`, { lineGap: 6 });
    doc.text(`Номер автомобиля: ${repair.car_number}`, { lineGap: 6 });
    doc.text(`Дата создания заявки: ${formatDate(repair.request_creation_date)}`, { lineGap: 6 });
    doc.text(`Статус заявки: ${repair.request_status}`, { lineGap: 6 });
    if (repair.repair_payment_date) {
      doc.text(`Дата оплаты: ${formatDate(repair.repair_payment_date)}`, { lineGap: 6 });
    }
    doc.moveDown(1);

    // Информация о клиенте
    if (client) {
      doc.fontSize(14).text('КЛИЕНТ:', { lineGap: 6 });
      doc.text(`ФИО: ${client.full_name || 'Неизвестно'}`, { lineGap: 6 });
    }

    // Информация о механике
    if (mechanic) {
      doc.fontSize(14).text('МЕХАНИК:', { lineGap: 6 });
      doc.text(`ФИО: ${getDriverFio(mechanic)}`, { lineGap: 6 });
    }

    // Информация о сотруднике
    if (employee) {
      doc.fontSize(14).text('СОТРУДНИК:', { lineGap: 6 });
      doc.text(`ФИО: ${getDriverFio(employee)}`, { lineGap: 6 });
    }

    doc.moveDown(2);
    
    // Разделительная линия
    doc.moveTo(50, doc.y).lineTo(550, doc.y).stroke();
    doc.moveDown(1);
    
    // Место для подписей
    doc.fontSize(14).text('ПОДПИСИ И ПЕЧАТИ:', { align: 'center', lineGap: 8 });
    doc.moveDown(1);
    
    // Создаем таблицу для подписей
    const startY = doc.y;
    
    // Подпись механика (левая сторона)
    doc.fontSize(14).text('Механик:', 50, startY);
    doc.moveTo(120, startY + 15).lineTo(300, startY + 15).stroke();
    doc.fontSize(14).text('(ФИО, подпись)', 120, startY + 20);
    
    // Подпись клиента (правая сторона)
    doc.fontSize(14).text('Клиент:', 350, startY);
    doc.moveTo(420, startY + 15).lineTo(550, startY + 15).stroke();
    doc.fontSize(14).text('(ФИО, подпись)', 420, startY + 20);
    
    doc.moveDown(2);
    
    // Место для печати организации
    doc.fontSize(14).text('Печать организации:', 50, doc.y);
    doc.moveTo(200, doc.y + 15).lineTo(550, doc.y + 15).stroke();
    doc.fontSize(14).text('(оттиск печати)', 200, doc.y + 20);
    
    doc.moveDown(2);
    
    // Дата создания акта
    doc.fontSize(14).text(`Дата создания акта: ${new Date().toLocaleString('ru-RU')}`, { align: 'right' });

    doc.end();
  } catch (error) {
    console.error('Ошибка формирования акта о ремонте:', error);
    if (!res.headersSent) {
      res.status(500).json({ error: 'Ошибка формирования акта' });
    }
  }
};

const getCarsReport = async (req, res) => {
  const { startDate, endDate, format } = req.query;
  try {
    const result = await pool.query(
      `SELECT * FROM cars ORDER BY id`
    );
    const cars = result.rows;

    // Получаем данные водителей
    const driversRes = await pool.query('SELECT * FROM drivers');
    const drivers = driversRes.rows;

    if (format === 'excel') {
      // Создаем Excel файл
      const wb = XLSX.utils.book_new();
      const ws = XLSX.utils.json_to_sheet(cars.map(car => ({
        'ID автомобиля': car.id,
        'Гос. номер': car.car_number,
        'Количество мест': car.seats_count,
        'ID водителя': car.driver_id,
        'ФИО водителя': getDriverFio(drivers.find(d => d.id === car.driver_id))
      })));
      
      XLSX.utils.book_append_sheet(wb, ws, 'Автомобили');
      
      res.setHeader('Content-Disposition', 'attachment; filename="cars_report.xlsx"');
      res.type('application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
      
      const buffer = XLSX.write(wb, { type: 'buffer', bookType: 'xlsx' });
      res.send(buffer);
    } else if (format === 'pdf') {
      const doc = new PDFDocument();
      doc.font(path.join(__dirname, '../../fonts', 'DejaVuSans.ttf'));
      res.setHeader('Content-Disposition', 'attachment; filename="cars_report.pdf"');
      res.type('application/pdf');
      doc.pipe(res);

      doc.fontSize(16).text('Отчёт по автомобилям', { lineGap: 8 });
      doc.moveDown(0.5);
      doc.fontSize(12).text(`Период: ${startDate} — ${endDate}`, { lineGap: 6 });
      doc.text(`Общее количество автомобилей: ${cars.length}`, { lineGap: 6 });
      doc.moveDown();

      cars.forEach((car, i) => {
        const driver = drivers.find(d => d.id === car.driver_id);
        doc.text(
          `${i + 1}. ID автомобиля: ${car.id}
          Гос. номер: ${car.car_number}
          Количество мест: ${car.seats_count}
          Водитель: ${getDriverFio(driver)}`,
          { lineGap: 10 }
        );
        doc.moveDown(0.5);
      });
      doc.end();
    } else {
      res.status(400).json({ error: 'Unknown format' });
    }
  } catch (error) {
    console.error('Ошибка формирования отчёта по автомобилям:', error);
    if (!res.headersSent) {
      res.status(500).json({ error: 'Ошибка формирования отчёта' });
    }
  }
};

const getDriversReport = async (req, res) => {
  const { startDate, endDate, format } = req.query;
  try {
    const result = await pool.query(
      `SELECT * FROM drivers ORDER BY id`
    );
    const drivers = result.rows;

    if (format === 'excel') {
      // Создаем Excel файл
      const wb = XLSX.utils.book_new();
      const ws = XLSX.utils.json_to_sheet(drivers.map(driver => ({
        'ID водителя': driver.id,
        'Фамилия': driver.last_name,
        'Имя': driver.first_name,
        'Отчество': driver.middle_name || '',
        'Телефон': driver.phone_number
      })));
      
      XLSX.utils.book_append_sheet(wb, ws, 'Водители');
      
      res.setHeader('Content-Disposition', 'attachment; filename="drivers_report.xlsx"');
      res.type('application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
      
      const buffer = XLSX.write(wb, { type: 'buffer', bookType: 'xlsx' });
      res.send(buffer);
    } else if (format === 'pdf') {
      const doc = new PDFDocument();
      doc.font(path.join(__dirname, '../../fonts', 'DejaVuSans.ttf'));
      res.setHeader('Content-Disposition', 'attachment; filename="drivers_report.pdf"');
      res.type('application/pdf');
      doc.pipe(res);

      doc.fontSize(16).text('Отчёт по водителям', { lineGap: 8 });
      doc.moveDown(0.5);
      doc.fontSize(12).text(`Период: ${startDate} — ${endDate}`, { lineGap: 6 });
      doc.text(`Общее количество водителей: ${drivers.length}`, { lineGap: 6 });
      doc.moveDown();

      drivers.forEach((driver, i) => {
        doc.text(
          `${i + 1}. ID водителя: ${driver.id}
          ФИО: ${getDriverFio(driver)}
          Телефон: ${driver.phone_number}`,
          { lineGap: 10 }
        );
        doc.moveDown(0.5);
      });
      doc.end();
    } else {
      res.status(400).json({ error: 'Unknown format' });
    }
  } catch (error) {
    console.error('Ошибка формирования отчёта по водителям:', error);
    if (!res.headersSent) {
      res.status(500).json({ error: 'Ошибка формирования отчёта' });
    }
  }
};

const getClientsReport = async (req, res) => {
  const { startDate, endDate, format } = req.query;
  try {
    const result = await pool.query(
      `SELECT * FROM clients ORDER BY id`
    );
    const clients = result.rows;

    if (format === 'excel') {
      // Создаем Excel файл
      const wb = XLSX.utils.book_new();
      const ws = XLSX.utils.json_to_sheet(clients.map(client => ({
        'ID клиента': client.id,
        'ФИО': client.full_name,
        'Телефон': client.phone_number
      })));
      
      XLSX.utils.book_append_sheet(wb, ws, 'Клиенты');
      
      res.setHeader('Content-Disposition', 'attachment; filename="clients_report.xlsx"');
      res.type('application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
      
      const buffer = XLSX.write(wb, { type: 'buffer', bookType: 'xlsx' });
      res.send(buffer);
    } else if (format === 'pdf') {
      const doc = new PDFDocument();
      doc.font(path.join(__dirname, '../../fonts', 'DejaVuSans.ttf'));
      res.setHeader('Content-Disposition', 'attachment; filename="clients_report.pdf"');
      res.type('application/pdf');
      doc.pipe(res);

      doc.fontSize(16).text('Отчёт по клиентам', { lineGap: 8 });
      doc.moveDown(0.5);
      doc.fontSize(12).text(`Период: ${startDate} — ${endDate}`, { lineGap: 6 });
      doc.text(`Общее количество клиентов: ${clients.length}`, { lineGap: 6 });
      doc.moveDown();

      clients.forEach((client, i) => {
        doc.text(
          `${i + 1}. ID клиента: ${client.id}
          ФИО: ${client.full_name}
          Телефон: ${client.phone_number}`,
          { lineGap: 10 }
        );
        doc.moveDown(0.5);
      });
      doc.end();
    } else {
      res.status(400).json({ error: 'Unknown format' });
    }
  } catch (error) {
    console.error('Ошибка формирования отчёта по клиентам:', error);
    if (!res.headersSent) {
      res.status(500).json({ error: 'Ошибка формирования отчёта' });
    }
  }
};

const getEmployeesReport = async (req, res) => {
  const { startDate, endDate, format } = req.query;
  try {
    const result = await pool.query(
      `SELECT * FROM employees ORDER BY id`
    );
    const employees = result.rows;

    if (format === 'excel') {
      // Создаем Excel файл
      const wb = XLSX.utils.book_new();
      const ws = XLSX.utils.json_to_sheet(employees.map(employee => ({
        'ID сотрудника': employee.id,
        'Фамилия': employee.last_name,
        'Имя': employee.first_name,
        'Отчество': employee.middle_name || '',
        'Дата рождения': employee.birth_date ? new Date(employee.birth_date).toLocaleDateString('ru-RU') : '',
        'Телефон': employee.phone_number,
        'Дата приема': employee.start_date ? new Date(employee.start_date).toLocaleDateString('ru-RU') : '',
        'Должность': employee.position
      })));
      
      XLSX.utils.book_append_sheet(wb, ws, 'Сотрудники');
      
      res.setHeader('Content-Disposition', 'attachment; filename="employees_report.xlsx"');
      res.type('application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
      
      const buffer = XLSX.write(wb, { type: 'buffer', bookType: 'xlsx' });
      res.send(buffer);
    } else if (format === 'pdf') {
      const doc = new PDFDocument();
      doc.font(path.join(__dirname, '../../fonts', 'DejaVuSans.ttf'));
      res.setHeader('Content-Disposition', 'attachment; filename="employees_report.pdf"');
      res.type('application/pdf');
      doc.pipe(res);

      doc.fontSize(16).text('Отчёт по сотрудникам', { lineGap: 8 });
      doc.moveDown(0.5);
      doc.fontSize(12).text(`Период: ${startDate} — ${endDate}`, { lineGap: 6 });
      doc.text(`Общее количество сотрудников: ${employees.length}`, { lineGap: 6 });
      doc.moveDown();

      employees.forEach((employee, i) => {
        doc.text(
          `${i + 1}. ID сотрудника: ${employee.id}
          ФИО: ${getDriverFio(employee)}
          Дата рождения: ${employee.birth_date ? formatDate(employee.birth_date) : 'Не указана'}
          Телефон: ${employee.phone_number}
          Дата приема: ${employee.start_date ? formatDate(employee.start_date) : 'Не указана'}
          Должность: ${employee.position || 'Не указана'}`,
          { lineGap: 10 }
        );
        doc.moveDown(0.5);
      });
      doc.end();
    } else {
      res.status(400).json({ error: 'Unknown format' });
    }
  } catch (error) {
    console.error('Ошибка формирования отчёта по сотрудникам:', error);
    if (!res.headersSent) {
      res.status(500).json({ error: 'Ошибка формирования отчёта' });
    }
  }
};

const getPassengersReport = async (req, res) => {
  const { startDate, endDate, format } = req.query;
  try {
    const result = await pool.query(
      `SELECT * FROM passengers ORDER BY id`
    );
    const passengers = result.rows;

    if (format === 'excel') {
      // Создаем Excel файл
      const wb = XLSX.utils.book_new();
      const ws = XLSX.utils.json_to_sheet(passengers.map(passenger => ({
        'ID пассажира': passenger.id,
        'ФИО': passenger.full_name,
        'Телефон': passenger.phone_number
      })));
      
      XLSX.utils.book_append_sheet(wb, ws, 'Пассажиры');
      
      res.setHeader('Content-Disposition', 'attachment; filename="passengers_report.xlsx"');
      res.type('application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
      
      const buffer = XLSX.write(wb, { type: 'buffer', bookType: 'xlsx' });
      res.send(buffer);
    } else if (format === 'pdf') {
      const doc = new PDFDocument();
      doc.font(path.join(__dirname, '../../fonts', 'DejaVuSans.ttf'));
      res.setHeader('Content-Disposition', 'attachment; filename="passengers_report.pdf"');
      res.type('application/pdf');
      doc.pipe(res);

      doc.fontSize(16).text('Отчёт по пассажирам', { lineGap: 8 });
      doc.moveDown(0.5);
      doc.fontSize(12).text(`Период: ${startDate} — ${endDate}`, { lineGap: 6 });
      doc.text(`Общее количество пассажиров: ${passengers.length}`, { lineGap: 6 });
      doc.moveDown();

      passengers.forEach((passenger, i) => {
        doc.text(
          `${i + 1}. ID пассажира: ${passenger.id}
          ФИО: ${passenger.full_name}
          Телефон: ${passenger.phone_number}`,
          { lineGap: 10 }
        );
        doc.moveDown(0.5);
      });
      doc.end();
    } else {
      res.status(400).json({ error: 'Unknown format' });
    }
  } catch (error) {
    console.error('Ошибка формирования отчёта по пассажирам:', error);
    if (!res.headersSent) {
      res.status(500).json({ error: 'Ошибка формирования отчёта' });
    }
  }
};

const getSuppliersReport = async (req, res) => {
  const { startDate, endDate, format } = req.query;
  try {
    const result = await pool.query(
      `SELECT * FROM suppliers ORDER BY id`
    );
    const suppliers = result.rows;

    if (format === 'excel') {
      // Создаем Excel файл
      const wb = XLSX.utils.book_new();
      const ws = XLSX.utils.json_to_sheet(suppliers.map(supplier => ({
        'ID поставщика': supplier.id,
        'Название': supplier.supplier_name,
        'Адрес': supplier.supplier_address,
        'Телефон': supplier.supplier_phone_number
      })));
      
      XLSX.utils.book_append_sheet(wb, ws, 'Поставщики');
      
      res.setHeader('Content-Disposition', 'attachment; filename="suppliers_report.xlsx"');
      res.type('application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
      
      const buffer = XLSX.write(wb, { type: 'buffer', bookType: 'xlsx' });
      res.send(buffer);
    } else if (format === 'pdf') {
      const doc = new PDFDocument();
      doc.font(path.join(__dirname, '../../fonts', 'DejaVuSans.ttf'));
      res.setHeader('Content-Disposition', 'attachment; filename="suppliers_report.pdf"');
      res.type('application/pdf');
      doc.pipe(res);

      doc.fontSize(16).text('Отчёт по поставщикам', { lineGap: 8 });
      doc.moveDown(0.5);
      doc.fontSize(12).text(`Период: ${startDate} — ${endDate}`, { lineGap: 6 });
      doc.text(`Общее количество поставщиков: ${suppliers.length}`, { lineGap: 6 });
      doc.moveDown();

      suppliers.forEach((supplier, i) => {
        doc.text(
          `${i + 1}. ID поставщика: ${supplier.id}
          Название: ${supplier.supplier_name}
          Адрес: ${supplier.supplier_address}
          Телефон: ${supplier.supplier_phone_number}`,
          { lineGap: 10 }
        );
        doc.moveDown(0.5);
      });
      doc.end();
    } else {
      res.status(400).json({ error: 'Unknown format' });
    }
  } catch (error) {
    console.error('Ошибка формирования отчёта по поставщикам:', error);
    if (!res.headersSent) {
      res.status(500).json({ error: 'Ошибка формирования отчёта' });
    }
  }
};

module.exports = {
  getTripsReport,
  getRepairsReport,
  getCarsReport,
  getDriversReport,
  getClientsReport,
  getEmployeesReport,
  getPassengersReport,
  getSuppliersReport,
  getTripAct,
  getRepairAct
}; 