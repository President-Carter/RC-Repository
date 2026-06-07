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

function App() {
    const [page, setPage] = useState('login')
    const [token, setToken] = useState(null)
    const [message, setMessage] = useState('')
    const [errors, setErrors] = useState({})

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
        if (data.message) setPage('login')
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
        if (!validate('swiftCode', body.swiftCode)) newErrors.swiftCode = 'Invalid SWIFT code'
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
        <div style={{ maxWidth: 400, margin: '50px auto', fontFamily: 'Arial' }}>
            <h1>Payment Portal</h1>
            {message && <p style={{ color: 'red' }}>{message}</p>}

            {page === 'login' && (
                <form onSubmit={handleLogin}>
                    <h2>Login</h2>
                    <input name="accountNumber" placeholder="Account Number" required /><br />
                    {errors.accountNumber && <p style={{ color: 'red', fontSize: 12 }}>{errors.accountNumber}</p>}
                    <br />
                    <input name="password" type="password" placeholder="Password" required /><br />
                    {errors.password && <p style={{ color: 'red', fontSize: 12 }}>{errors.password}</p>}
                    <br />
                    <button type="submit">Login</button>
                    <p onClick={() => setPage('register')} style={{ cursor: 'pointer', color: 'blue' }}>Register here</p>
                </form>
            )}

            {page === 'register' && (
                <form onSubmit={handleRegister}>
                    <h2>Register</h2>
                    <input name="fullName" placeholder="Full Name" required /><br />
                    {errors.fullName && <p style={{ color: 'red', fontSize: 12 }}>{errors.fullName}</p>}
                    <br />
                    <input name="idNumber" placeholder="ID Number (13 digits)" required /><br />
                    {errors.idNumber && <p style={{ color: 'red', fontSize: 12 }}>{errors.idNumber}</p>}
                    <br />
                    <input name="accountNumber" placeholder="Account Number" required /><br />
                    {errors.accountNumber && <p style={{ color: 'red', fontSize: 12 }}>{errors.accountNumber}</p>}
                    <br />
                    <input name="password" type="password" placeholder="Password" required /><br />
                    {errors.password && <p style={{ color: 'red', fontSize: 12 }}>{errors.password}</p>}
                    <br />
                    <button type="submit">Register</button>
                    <p onClick={() => setPage('login')} style={{ cursor: 'pointer', color: 'blue' }}>Back to Login</p>
                </form>
            )}

            {page === 'payment' && (
                <form onSubmit={handlePayment}>
                    <h2>Make Payment</h2>
                    <input name="amount" placeholder="Amount" required /><br />
                    {errors.amount && <p style={{ color: 'red', fontSize: 12 }}>{errors.amount}</p>}
                    <br />
                    <select name="currency">
                        <option>USD</option>
                        <option>EUR</option>
                        <option>GBP</option>
                        <option>ZAR</option>
                    </select><br /><br />
                    <input name="swiftCode" placeholder="SWIFT Code (e.g. ABCDZA22)" required /><br />
                    {errors.swiftCode && <p style={{ color: 'red', fontSize: 12 }}>{errors.swiftCode}</p>}
                    <br />
                    <input name="recipientAccount" placeholder="Recipient Account Number" required /><br />
                    {errors.recipientAccount && <p style={{ color: 'red', fontSize: 12 }}>{errors.recipientAccount}</p>}
                    <br />
                    <button type="submit">Pay Now</button>
                    <p onClick={() => { setToken(null); setPage('login') }} style={{ cursor: 'pointer', color: 'blue' }}>Logout</p>
                </form>
            )}
        </div>
    )
}

export default App