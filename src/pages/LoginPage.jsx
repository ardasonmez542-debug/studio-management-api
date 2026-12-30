// Yönetici giriş ekranı.
import EditForm from '../components/EditForm.jsx';
import Icon from '../components/Icon.jsx';
import { GYM_NAME } from '../gym.js';
import { login } from '../services/auth.service.js';

const fields = [
  { name: 'username', label: 'Kullanıcı adı', required: true, autoComplete: 'username', autoFocus: true },
  { name: 'password', label: 'Şifre', type: 'password', required: true, autoComplete: 'current-password' },
];

// Süs amaçlı halter çizimi.
function Barbell() {
  return (
    <div className="login-art" aria-hidden="true">
      <svg viewBox="0 0 520 420" preserveAspectRatio="xMidYMid slice">
        <rect x="0" y="203" width="520" height="14" fill="#8f979c" />
        <rect x="118" y="186" width="16" height="48" rx="3" fill="#b9c0c4" />
        <rect x="140" y="30" width="54" height="360" rx="12" fill="#c5352b" />
        <rect x="200" y="30" width="46" height="360" rx="12" fill="#2a5cab" />
        <rect x="252" y="62" width="40" height="296" rx="11" fill="#e2b52d" />
        <rect x="298" y="104" width="34" height="212" rx="10" fill="#2b8a5b" />
        <rect x="338" y="172" width="26" height="76" rx="5" fill="#b9c0c4" />
      </svg>
    </div>
  );
}

export default function LoginPage({ onLogin }) {
  async function signIn(values) {
    const admin = await login(values);
    onLogin(admin);
  }

  return (
    <main className="login">
      <section>
        <p className="brand">
          <span className="brand-mark"><Icon name="gym" size={22} /></span>
          {GYM_NAME}
        </p>
        <h1>Yönetici girişi</h1>
        <EditForm initial={{ username: '', password: '' }} label="Giriş yap" fields={fields} onSave={signIn} />
      </section>
      <Barbell />
    </main>
  );
}
