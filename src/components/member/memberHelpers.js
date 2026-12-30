// Üye sayfalarının ortak kullandığı küçük parçalar.
import { searchKey } from '../../format.js';

export const memberStatus = (member) => (member.isActive ? member.status : 'archived');

const onlyDigits = (text) => text.replace(/\D/g, '');

// Ada göre arar; en az 3 rakam yazıldıysa telefona da bakar.
export function findMembers(members, query) {
  const name = searchKey(query.trim());
  const digits = onlyDigits(query);
  return members.filter((member) => {
    const nameMatches = searchKey(member.name).includes(name);
    const phoneMatches = digits.length >= 3 && onlyDigits(member.phone).includes(digits);
    return nameMatches || phoneMatches;
  });
}

// Yeni üye ve üye düzenleme formu aynı alanları kullanır.
export const memberFields = [
  { name: 'name', label: 'Ad soyad', required: true, minLength: 2, maxLength: 100, autoComplete: 'off' },
  { name: 'phone', label: 'Telefon', type: 'tel', maxLength: 20, autoComplete: 'off', placeholder: '0555 000 00 00' },
  { name: 'email', label: 'E-posta', type: 'email', maxLength: 150, autoComplete: 'off' },
  { name: 'notes', label: 'Not', type: 'textarea', maxLength: 500, help: 'Sağlık durumu veya hatırlanması gereken bir bilgi' },
];

// API boş metni geçersiz telefon sayar; boş alanlar null gönderilir.
export const memberBody = (values) => ({
  name: values.name,
  phone: values.phone.trim() || null,
  email: values.email.trim() || null,
  notes: values.notes,
});
