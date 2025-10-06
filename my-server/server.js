const express = require('express');
const cors = require('cors');

// Import routes
const genericRoutes = require('./src/routes/genericRoutes');
const reportsRoutes = require('./src/routes/reportsRoutes');
const repairsRoutes = require('./src/routes/repairsRoutes');
const authRoutes = require('./src/routes/authRoutes');

// Настройка сервера
const app = express();
const port = 5000;

// Middleware
app.use(cors());
app.use(express.json());


// Routes
app.use('/api/auth', authRoutes);
app.use('/api/reports', reportsRoutes);
app.use('/api/repairs', repairsRoutes);
app.use('/api', genericRoutes);

// Запуск сервера
app.listen(port, () => {
  console.log(`Сервер работает на порту ${port}`);
});




