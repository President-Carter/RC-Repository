import { useState } from 'react'

const PATTERNS = {
  fullName: /^[a-zA-Z\s]{2,50}$/,
  idNumber: /^\d{13}$/,
  accountNumber: /^\d{6,20}$/,
  password: /^(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/,
  amount: /^\d+(\.\d{1,2})?$/,
  swiftCode: /^[A-Z]{4}[A-Z]{2}[A-Z0-9]{2}([A-Z0-9]{3})?$/,
  recipientAccount: /^\d{6,20}$/
}

function validate(field, value) {
  if (!PATTERNS[field]) return true
  return PATTERNS[field].test(value)
}

const styles = {
  page: { minHeight: '100vh', background: 'linear-gradient(135deg, #1a1a2e, #16213e, #0f3460)', display: 'flex', alignItems: 'center', justifyContent: 'center', fontFamily: 'Segoe UI, sans-serif' },
  card: { background: 'rgba(255,255,255,0.05)', backdropFilter: 'blur(10px)', border: '1px solid rgba(255,255,255,0.1)', borderRadius: 20, padding: '40px', width: '100%', maxWidth: 420, boxShadow: '0 25px 45px rgba(0,0,0,0.3)' },
  title: { color: '#fff', fontSize: 28, fontWeight: 700, textAlign: 'center', marginBottom: 8 },
  subtitle: { color: '#a0aec0', fontSize: 14, textAlign: 'center', marginBottom: 30 },
  input: { width: '100%', padding: '12px 16px', marginBottom: 8, borderRadius: 10, border: '1px solid rgba(255,255,255,0.15)', background: 'rgba(255,255,255,0.08)', color: '#fff', fontSize: 14, outline: 'none', boxSizing: 'border-box' },
  select: { width: '100%', padding: '12px 16px', marginBottom: 16, borderRadius: 10, border: '1px solid rgba(255,255,255,0.15)', background: 'rgba(255,255,255,0.08)', color: '#fff', fontSize: 14, outline: 'none', boxSizing: 'border-box' },
  button: { width: '100%', padding: '13px', borderRadius: 10, border: 'none', background: 'linear-gradient(135deg, #667eea, #764ba2)', color: '#fff', fontSize: 16, fontWeight: 600, cursor: 'pointer', marginTop: 8 },
  link: { color: '#667eea', textAlign: 'center', cursor: 'pointer', marginTop: 16, fontSize: 14 },
  error: { color: '#fc8181', fontSize: 12, marginBottom: 8 },
  success: { color: '#68d391', fontSize: 14, textAlign: 'center', marginBottom: 16 },
  label: { color: '#a0aec0', fontSize: 12, marginBottom: 4, display: 'block' }
}

function App() {
  const [page, setPage] = useState('login')
  const [token, setToken] = useState(null)
  const [message, setMessage] = useState('')
  const [errors, setErrors] = useState({})

  const goTo = (p) => { setPage(p); setMessage(''); setErrors({}) }

  const handleLogin = async (e) => {
    e.preventDefault()
    const accountNumber = e.target.accountNumber.value
    const password = e.target.password.value
    const newErrors = {}
    if (!validate('accountNumber', accountNumber)) newErrors.accountNumber = 'Invalid account number'
    if (!validate('password', password)) newErrors.password = 'Invalid password format'
    if (Object.keys(newErrors).length > 0) { setErrors(newErrors); return }
    setErrors({})
    const res = await fetch('http://localhost:3001/api/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ accountNumber, password })
    })
    const data = await res.json()
    if (data.token) { setToken(data.token); setPage('payment') }
    else setMessage(data.error)
  }

  const handleRegister = async (e) => {
    e.preventDefault()
    const body = {
      fullName: e.target.fullName.value,
      idNumber: e.target.idNumber.value,
      accountNumber: e.target.accountNumber.value,
      password: e.target.password.value
    }
    const newErrors = {}
    if (!validate('fullName', body.fullName)) newErrors.fullName = 'Name must be 2-50 letters only'
    if (!validate('idNumber', body.idNumber)) newErrors.idNumber = 'ID must be exactly 13 digits'
    if (!validate('accountNumber', body.accountNumber)) newErrors.accountNumber = 'Account number must be 6-20 digits'
    if (!validate('password', body.password)) newErrors.password = 'Password needs 8+ chars, uppercase, number & special character'
    if (Object.keys(newErrors).length > 0) { setErrors(newErrors); return }
    setErrors({})
    const res = await fetch('http://localhost:3001/api/register', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    })
    const data = await res.json()
    setMessage(data.message || data.error)
    if (data.message) goTo('login')
  }

  const handleReset = async (e) => {
    e.preventDefault()
    const body = {
      accountNumber: e.target.accountNumber.value,
      idNumber: e.target.idNumber.value,
      newPassword: e.target.newPassword.value
    }
    const newErrors = {}
    if (!validate('accountNumber', body.accountNumber)) newErrors.accountNumber = 'Invalid account number'
    if (!validate('idNumber', body.idNumber)) newErrors.idNumber = 'ID must be exactly 13 digits'
    if (!validate('password', body.newPassword)) newErrors.newPassword = 'Password needs 8+ chars, uppercase, number & special character'
    if (Object.keys(newErrors).length > 0) { setErrors(newErrors); return }
    setErrors({})
    const res = await fetch('http://localhost:3001/api/reset-password', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    })
    const data = await res.json()
    setMessage(data.message || data.error)
    if (data.message) goTo('login')
  }

  const handlePayment = async (e) => {
    e.preventDefault()
    const body = {
      amount: e.target.amount.value,
      currency: e.target.currency.value,
      swiftCode: e.target.swiftCode.value,
      recipientAccount: e.target.recipientAccount.value
    }
    const newErrors = {}
    if (!validate('amount', body.amount)) newErrors.amount = 'Invalid amount'
    if (!validate('swiftCode', body.swiftCode)) newErrors.swiftCode = 'Invalid SWIFT code format'
    if (!validate('recipientAccount', body.recipientAccount)) newErrors.recipientAccount = 'Invalid account number'
    if (Object.keys(newErrors).length > 0) { setErrors(newErrors); return }
    setErrors({})
    const res = await fetch('http://localhost:3001/api/payment', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', Authorization: token },
      body: JSON.stringify(body)
    })
    const data = await res.json()
    setMessage(data.message || data.error)
  }

  return (
    <div style={styles.page}>
      <div style={styles.card}>
        <h1 style={styles.title}>🏦 Payment Portal</h1>
        {message && <p style={message.toLowerCase().includes('success') ? styles.success : styles.error}>{message}</p>}

        {page === 'login' && (
          <>
            <p style={styles.subtitle}>Sign in to your account</p>
            <form onSubmit={handleLogin}>
              <label style={styles.label}>Account Number</label>
              <input style={styles.input} name="accountNumber" placeholder="Enter account number" required />
              {errors.accountNumber && <p style={styles.error}>{errors.accountNumber}</p>}
              <label style={styles.label}>Password</label>
              <input style={styles.input} name="password" type="password" placeholder="Enter password" required />
              {errors.password && <p style={styles.error}>{errors.password}</p>}
              <button style={styles.button} type="submit">Login</button>
            </form>
            <p style={styles.link} onClick={() => goTo('reset')}>Forgot your password?</p>
            <p style={styles.link} onClick={() => goTo('register')}>Don't have an account? Register here</p>
          </>
        )}

        {page === 'register' && (
          <>
            <p style={styles.subtitle}>Create your account</p>
            <form onSubmit={handleRegister}>
              <label style={styles.label}>Full Name</label>
              <input style={styles.input} name="fullName" placeholder="Enter full name" required />
              {errors.fullName && <p style={styles.error}>{errors.fullName}</p>}
              <label style={styles.label}>ID Number</label>
              <input style={styles.input} name="idNumber" placeholder="13-digit ID number" required />
              {errors.idNumber && <p style={styles.error}>{errors.idNumber}</p>}
              <label style={styles.label}>Account Number</label>
              <input style={styles.input} name="accountNumber" placeholder="Enter account number" required />
              {errors.accountNumber && <p style={styles.error}>{errors.accountNumber}</p>}
              <label style={styles.label}>Password</label>
              <input style={styles.input} name="password" type="password" placeholder="Min 8 chars, uppercase, number, symbol" required />
              {errors.password && <p style={styles.error}>{errors.password}</p>}
              <button style={styles.button} type="submit">Register</button>
            </form>
            <p style={styles.link} onClick={() => goTo('login')}>Already have an account? Login</p>
          </>
        )}

        {page === 'reset' && (
          <>
            <p style={styles.subtitle}>Reset your password using your ID number</p>
            <form onSubmit={handleReset}>
              <label style={styles.label}>Account Number</label>
              <input style={styles.input} name="accountNumber" placeholder="Enter account number" required />
              {errors.accountNumber && <p style={styles.error}>{errors.accountNumber}</p>}
              <label style={styles.label}>ID Number</label>
              <input style={styles.input} name="idNumber" placeholder="13-digit ID number" required />
              {errors.idNumber && <p style={styles.error}>{errors.idNumber}</p>}
              <label style={styles.label}>New Password</label>
              <input style={styles.input} name="newPassword" type="password" placeholder="Min 8 chars, uppercase, number, symbol" required />
              {errors.newPassword && <p style={styles.error}>{errors.newPassword}</p>}
              <button style={styles.button} type="submit">Reset Password</button>
            </form>
            <p style={styles.link} onClick={() => goTo('login')}>Back to Login</p>
          </>
        )}

        {page === 'payment' && (
          <>
            <p style={styles.subtitle}>Make an international payment</p>
            <form onSubmit={handlePayment}>
              <label style={styles.label}>Amount</label>
              <input style={styles.input} name="amount" placeholder="e.g. 1000.00" required />
              {errors.amount && <p style={styles.error}>{errors.amount}</p>}
              <label style={styles.label}>Currency</label>
              <select style={styles.select} name="currency">
                <option>USD</option>
                <option>EUR</option>
                <option>GBP</option>
                <option>ZAR</option>
              </select>
              <label style={styles.label}>SWIFT Code</label>
              <input style={styles.input} name="swiftCode" placeholder="e.g. ABCDZA22" required />
              {errors.swiftCode && <p style={styles.error}>{errors.swiftCode}</p>}
              <label style={styles.label}>Recipient Account Number</label>
              <input style={styles.input} name="recipientAccount" placeholder="Enter recipient account" required />
              {errors.recipientAccount && <p style={styles.error}>{errors.recipientAccount}</p>}
              <button style={styles.button} type="submit">💳 Pay Now</button>
            </form>
            <p style={styles.link} onClick={() => { setToken(null); goTo('login') }}>Logout</p>
          </>
        )}
      </div>
    </div>
  )
}

export default App