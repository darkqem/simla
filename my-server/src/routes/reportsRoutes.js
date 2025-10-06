const express = require('express');
const router = express.Router();
const reportsController = require('../controllers/reportsController');

router.get('/trips', reportsController.getTripsReport);
router.get('/repairs', reportsController.getRepairsReport);
router.get('/cars', reportsController.getCarsReport);
router.get('/drivers', reportsController.getDriversReport);
router.get('/clients', reportsController.getClientsReport);
router.get('/employees', reportsController.getEmployeesReport);
router.get('/passengers', reportsController.getPassengersReport);
router.get('/suppliers', reportsController.getSuppliersReport);
router.get('/trip-act/:tripId', reportsController.getTripAct);
router.get('/repair-act/:repairId', reportsController.getRepairAct);

module.exports = router; 