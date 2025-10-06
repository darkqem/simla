const express = require('express');
const router = express.Router();
const repairsController = require('../controllers/repairsController');

router.get('/', repairsController.getAllRepairs);
router.get('/requests', repairsController.getAllRequests);
router.put('/requests/:requestId', repairsController.updateRequestStatus);
router.get('/:id', repairsController.getRepairById);
router.post('/', repairsController.createRepair);
router.put('/:id', repairsController.updateRepair);
router.delete('/:id', repairsController.deleteRepair);

module.exports = router;
