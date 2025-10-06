const pool = require('../config/db');

const login = async (req, res) => {
  const { username, password } = req.body;
  
  try {
    // Проверяем пользователя в базе данных
    const result = await pool.query(
      'SELECT * FROM login WHERE login = $1 AND pass = $2',
      [username, password]
    );
    
    if (result.rows.length > 0) {
      const user = result.rows[0];
      
      // Определяем роль на основе логина
      let role = 'user'; // роль по умолчанию
      if (username === 'admin') {
        role = 'admin';
      } else if (username === 'manager') {
        role = 'manager';
      } else if (username === 'mech') {
        role = 'mech';
      }
      
      res.json({
        success: true,
        role: role,
        message: 'Авторизация успешна'
      });
    } else {
      res.json({
        success: false,
        role: '',
        message: 'Неверный логин или пароль'
      });
    }
  } catch (error) {
    console.error('Ошибка авторизации:', error);
    res.status(500).json({
      success: false,
      role: '',
      message: 'Ошибка сервера'
    });
  }
};

module.exports = {
  login
};