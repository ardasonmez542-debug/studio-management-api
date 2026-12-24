// Yeni üye ve üye düzenleme aynı alanları kullanır.
export const memberFields = [
  { name: 'name', label: 'Ad soyad', required: true, minLength: 2, maxLength: 100, autoComplete: 'off' },
  { name: 'phone', label: 'Telefon', type: 'tel', maxLength: 20, autoComplete: 'off', placeholder: '0555 000 00 00' },
  { name: 'email', label: 'E-posta', type: 'email', maxLength: 150, autoComplete: 'off' },
  { name: 'notes', label: 'Not', type: 'textarea', maxLength: 500, help: 'Sağlık durumu veya hatırlanması gereken bir bilgi' },
];
// API boş metni geçersiz telefon sayar; boş alanlar null gönderilir.
export const memberBody = ({ name, phone, email, notes }) => ({ name, phone: phone.trim() || null, email: email.trim() || null, notes });
