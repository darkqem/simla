const pool = require('../config/db');

// Получение всех ремонтов с информацией о заявках
const getAllRepairs = async (req, res) => {
  try {
    const result = await pool.query(`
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
      ORDER BY r.id
    `);
    
    res.json(result.rows);
  } catch (error) {
    console.error('Ошибка при получении ремонтов:', error);
    res.status(500).json({ error: 'Ошибка при получении ремонтов' });
  }
};

// Получение ремонта по ID с информацией о заявке
const getRepairById = async (req, res) => {
  const { id } = req.params;
  try {
    const result = await pool.query(`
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
    `, [id]);
    
    if (result.rows.length === 0) {
      return res.status(404).json({ error: 'Ремонт не найден' });
    }

    res.json(result.rows[0]);
  } catch (error) {
    console.error('Ошибка при получении ремонта:', error);
    res.status(500).json({ error: 'Ошибка при получении ремонта' });
  }
};

// Создание нового ремонта
const createRepair = async (req, res) => {
  const data = req.body;
  try {
    // Проверяем, что заявка существует
    const requestCheck = await pool.query('SELECT id FROM requests WHERE id = $1', [data.request_id]);
    if (requestCheck.rows.length === 0) {
      return res.status(400).json({ error: 'Заявка с указанным ID не найдена' });
    }

    const result = await pool.query(`
      INSERT INTO repairs (request_id, mechanic_id, work_description, repair_cost, start_date, end_date)
      VALUES ($1, $2, $3, $4, $5, $6)
      RETURNING *
    `, [
      data.request_id,
      data.mechanic_id,
      data.work_description,
      data.repair_cost,
      data.start_date,
      data.end_date
    ]);
    
    res.status(201).json(result.rows[0]);
  } catch (error) {
    console.error('Ошибка при создании ремонта:', error);
    res.status(500).json({ error: 'Ошибка при создании ремонта' });
  }
};

// Обновление ремонта
const updateRepair = async (req, res) => {
  const { id } = req.params;
  const data = req.body;
  try {
    // Проверяем, что заявка существует (если request_id изменился)
    if (data.request_id) {
      const requestCheck = await pool.query('SELECT id FROM requests WHERE id = $1', [data.request_id]);
      if (requestCheck.rows.length === 0) {
        return res.status(400).json({ error: 'Заявка с указанным ID не найдена' });
      }
    }

    const result = await pool.query(`
      UPDATE repairs 
      SET request_id = $1, mechanic_id = $2, work_description = $3, 
          repair_cost = $4, start_date = $5, end_date = $6
      WHERE id = $7
      RETURNING *
    `, [
      data.request_id,
      data.mechanic_id,
      data.work_description,
      data.repair_cost,
      data.start_date,
      data.end_date,
      id
    ]);
    
    if (result.rows.length === 0) {
      return res.status(404).json({ error: 'Ремонт не найден' });
    }

    res.json(result.rows[0]);
  } catch (error) {
    console.error('Ошибка при обновлении ремонта:', error);
    res.status(500).json({ error: 'Ошибка при обновлении ремонта' });
  }
};

// Удаление ремонта
const deleteRepair = async (req, res) => {
  const { id } = req.params;
  try {
    const result = await pool.query('DELETE FROM repairs WHERE id = $1 RETURNING *', [id]);
    
    if (result.rows.length === 0) {
      return res.status(404).json({ error: 'Ремонт не найден' });
    }

    res.json({ message: 'Ремонт успешно удален' });
  } catch (error) {
    console.error('Ошибка при удалении ремонта:', error);
    res.status(500).json({ error: 'Ошибка при удалении ремонта' });
  }
};

// Получение всех заявок для выбора при создании ремонта
const getAllRequests = async (req, res) => {
  try {
    const result = await pool.query(`
      SELECT 
        r.id,
        r.client_id,
        r.fault_description,
        r.request_creation_date,
        r.employee_id,
        r.request_status,
        r.repair_payment_date,
        r.car_number,
        r.repair_cost,
        c.full_name as client_name
      FROM requests r
      LEFT JOIN clients c ON r.client_id = c.id
      ORDER BY r.id
    `);
    
    res.json(result.rows);
  } catch (error) {
    console.error('Ошибка при получении заявок:', error);
    res.status(500).json({ error: 'Ошибка при получении заявок' });
  }
};

const updateRequestStatus = async (req, res) => {
  const { requestId } = req.params;
  const { request_status, repair_payment_date } = req.body;
  
  console.log('Обновление статуса заявки:', { requestId, request_status, repair_payment_date });
  
  try {
    const result = await pool.query(`
      UPDATE requests 
      SET request_status = $1, repair_payment_date = $2
      WHERE id = $3
      RETURNING *
    `, [request_status, repair_payment_date, requestId]);
    
    console.log('Результат обновления:', result.rows);
    
    if (result.rows.length === 0) {
      return res.status(404).json({ error: 'Заявка не найдена' });
    }
    
    res.json(result.rows[0]);
  } catch (error) {
    console.error('Ошибка при обновлении статуса заявки:', error);
    res.status(500).json({ error: 'Ошибка при обновлении статуса заявки' });
  }
};

module.exports = {
  getAllRepairs,
  getRepairById,
  createRepair,
  updateRepair,
  deleteRepair,
  getAllRequests,
  updateRequestStatus
};
