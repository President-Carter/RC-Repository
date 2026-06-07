/* eslint-env node */
const express = require('express');
const cors = require('cors');
const helmet = require('helmet');
const bcrypt = require('bcryptjs');
const jwt = require('jsonwebtoken');
const rateLimit = require('express-rate-limit');
require('dotenv').config();

const app = express();

app.use(helmet());
app.use(cors({ origin: 'http://localhost:5173' }));
app.use(express.json());

const limiter = rateLimit({ windowMs: 15 * 60 * 1000, max: 100 });
app.use(limiter);

const users = [];
const transactions = [];

const NAME_REGEX = /^[a-zA-Z\s]{2,50}$/;
const ID_REGEX = /^\d{13}$/;
const ACCOUNT_REGEX = /^\d{6,20}$/;
const AMOUNT_REGEX = /^\d+(\.\d{1,2})?$/;
const SWIFT_REGEX = /^[A-Z]{6}[A-Z0-9]{2}([A-Z0-9]{3})?$/;
const PASSWORD_REGEX = /^(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/;

app.post('/api/register', async (req, res) => {
  const { fullName, idNumber, accountNumber, password } = req.body;
  if (!NAME_REGEX.test(fullName)) return res.status(400).json({ error: 'Invalid name' });
  if (!ID_REGEX.test(idNumber)) return res.status(400).json({ error: 'Invalid ID number' });
  if (!ACCOUNT_REGEX.test(accountNumber)) return res.status(400).json({ error: 'Invalid account number' });
  if (users.find(u => u.accountNumber === accountNumber)) return res.status(400).json({ error: 'Account already exists' });
  const hashed = await bcrypt.hash(password, 12);
  users.push({ fullName, idNumber, accountNumber, password: hashed, role: 'customer' });
  res.json({ message: 'Registered successfully' });
});

app.post('/api/login', async (req, res) => {
  const { accountNumber, password } = req.body;
  const user = users.find(u => u.accountNumber === accountNumber);
  if (!user) return res.status(401).json({ error: 'Invalid credentials' });
  const match = await bcrypt.compare(password, user.password);
  if (!match) return res.status(401).json({ error: 'Invalid credentials' });
  const token = jwt.sign({ accountNumber, role: user.role }, process.env.JWT_SECRET || 'secret123', { expiresIn: '1h' });
  res.json({ token, role: user.role });
});

app.post('/api/reset-password', async (req, res) => {
  const { accountNumber, idNumber, newPassword } = req.body;
  if (!ACCOUNT_REGEX.test(accountNumber)) return res.status(400).json({ error: 'Invalid account number' });
  if (!ID_REGEX.test(idNumber)) return res.status(400).json({ error: 'Invalid ID number' });
  if (!PASSWORD_REGEX.test(newPassword)) return res.status(400).json({ error: 'Invalid password format' });
  const user = users.find(u => u.accountNumber === accountNumber && u.idNumber === idNumber);
  if (!user) return res.status(404).json({ error: 'Account not found or ID number incorrect' });
  user.password = await bcrypt.hash(newPassword, 12);
  res.json({ message: 'Password reset successfully' });
});

app.post('/api/payment', (req, res) => {
  const { amount, currency, swiftCode, recipientAccount } = req.body;
  if (!AMOUNT_REGEX.test(amount)) return res.status(400).json({ error: 'Invalid amount' });
  if (!SWIFT_REGEX.test(swiftCode)) return res.status(400).json({ error: 'Invalid SWIFT code' });
  if (!ACCOUNT_REGEX.test(recipientAccount)) return res.status(400).json({ error: 'Invalid account' });
  transactions.push({ amount, currency, swiftCode, recipientAccount, verified: false });
  res.json({ message: 'Payment submitted' });
});

app.get('/api/transactions', (req, res) => {
  res.json(transactions);
});

app.listen(3001, () => console.log('Server running on port 3001'));