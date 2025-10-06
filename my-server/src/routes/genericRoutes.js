const express = require('express');
const router = express.Router();
const genericController = require('../controllers/genericController');

router.get('/:table', genericController.getAll);
router.get('/count/:table', genericController.getCount);
router.get('/:table/:id', genericController.getById);
router.post('/:table', genericController.create);
router.put('/:table/:id', genericController.update);
router.delete('/:table/:id', genericController.remove);

module.exports = router; 