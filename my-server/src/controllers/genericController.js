const pool = require('../config/db');

const getAll = async (req, res) => {
  const { table } = req.params;
  try {
    if (!table || /[^a-zA-Z0-9_]/.test(table)) {
      return res.status(400).json({ error: 'Неверное имя таблицы' });
    }

    const result = await pool.query(`SELECT * FROM ${table}`);
    
    if (result.rows.length === 0) {
      return res.status(404).json({ error: 'Данные не найдены' });
    }

    res.json(result.rows);
  } catch (error) {
    console.error('Ошибка при получении данных:', error);
    res.status(500).json({ error: 'Ошибка при получении данных' });
  }
};

const getById = async (req, res) => {
  const { table, id } = req.params;
  try {
    if (!table || /[^a-zA-Z0-9_]/.test(table) || !id || /[^0-9]/.test(id)) {
      return res.status(400).json({ error: 'Неверное имя таблицы или id' });
    }

    const result = await pool.query(`SELECT * FROM ${table} WHERE id = $1`, [id]);
    
    if (result.rows.length === 0) {
      return res.status(404).json({ error: 'Запись не найдена' });
    }

    res.json(result.rows[0]);
  } catch (error) {
    console.error('Ошибка при получении данных:', error);
    res.status(500).json({ error: 'Ошибка при получении данных' });
  }
};

const create = async (req, res) => {
  const { table } = req.params;
  const data = req.body;

  try {
    if (!table || /[^a-zA-Z0-9_]/.test(table)) {
      return res.status(400).json({ error: 'Неверное имя таблицы' });
    }

    const columns = Object.keys(data).join(', ');
    const values = Object.values(data);
    const placeholders = values.map((_, index) => `$${index + 1}`).join(', ');

    const query = `INSERT INTO ${table} (${columns}) VALUES (${placeholders}) RETURNING *`;
    const result = await pool.query(query, values);

    res.status(201).json(result.rows[0]);
  } catch (error) {
    console.error('Ошибка при добавлении данных:', error);
    res.status(500).json({ error: 'Ошибка при добавлении данных' });
  }
};

const update = async (req, res) => {
  const { table, id } = req.params;
  const updatedData = req.body;

  try {
    if (!table || /[^a-zA-Z0-9_]/.test(table) || !id || /[^0-9]/.test(id)) {
      return res.status(400).json({ error: 'Неверное имя таблицы или id' });
    }

    if (!updatedData || Object.keys(updatedData).length === 0) {
      return res.status(400).json({ error: 'Нет данных для обновления' });
    }

    const setClause = Object.keys(updatedData)
      .map((key, index) => `${key} = $${index + 1}`)
      .join(', ');

    const values = [...Object.values(updatedData), id];
    const query = `UPDATE ${table} SET ${setClause} WHERE id = $${values.length} RETURNING *`;

    const result = await pool.query(query, values);

    if (result.rows.length === 0) {
      return res.status(404).json({ error: 'Запись не найдена' });
    }

    res.json(result.rows[0]);
  } catch (error) {
    console.error('Ошибка при обновлении данных:', error);
    res.status(500).json({ error: 'Ошибка при обновлении данных' });
  }
};

const remove = async (req, res) => {
  const { table, id } = req.params;

  try {
    if (!table || /[^a-zA-Z0-9_]/.test(table) || !id || /[^0-9]/.test(id)) {
      return res.status(400).json({ error: 'Неверное имя таблицы или id' });
    }

    const query = `DELETE FROM ${table} WHERE id = $1 RETURNING *`;
    const result = await pool.query(query, [id]);

    if (result.rows.length === 0) {
      return res.status(404).json({ error: 'Запись не найдена' });
    }

    res.json(result.rows[0]);
  } catch (error) {
    console.error('Ошибка при удалении данных:', error);
    res.status(500).json({ error: 'Ошибка при удалении данных' });
  }
};

const getCount = async (req, res) => {
  const { table } = req.params;
  try {
    if (!table || /[^a-zA-Z0-9_]/.test(table)) {
      return res.status(400).json({ error: 'Неверное имя таблицы' });
    }

    const result = await pool.query(`SELECT MAX(id) FROM ${table}`);
    const maxId = result.rows[0].max || 0;

    res.json({ maxId: maxId + 1 });
  } catch (error) {
    console.error('Ошибка при подсчёте максимального ID:', error);
    res.status(500).json({ error: 'Ошибка при подсчёте записей' });
  }
};

module.exports = {
  getAll,
  getById,
  create,
  update,
  remove,
  getCount
}; 