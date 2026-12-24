// Alan tanımlarından form üretir; neyin kaydedileceğini sayfanın verdiği onSave belirler.
import { useState } from 'react';
import { ApiError } from '../api.js';
import { ErrorMessage } from './Feedback.jsx';

export default function EditForm({ initial, fields, onSave, label = 'Kaydet', onCancel }) {
  const [values, setValues] = useState(initial);
  const [error, setError] = useState(null);
  const [busy, setBusy] = useState(false);
  const change = (name, value) => { setValues((v) => ({ ...v, [name]: value })); setError(null); };
  async function submit(event) {
    event.preventDefault();
    setError(null);
    const form = event.currentTarget;
    if (!form.checkValidity()) {
      setError(new ApiError('Zorunlu alanları doldurun; tarih, saat ve tutar aralıklarını kontrol edin.', 400));
      form.querySelector(':invalid')?.focus();
      return;
    }
    if (typeof values.name === 'string' && values.name.trim().length < 2) {
      setError(new ApiError('Ad en az 2 karakter olmalıdır; yalnızca boşluk olamaz.', 400)); return;
    }
    setBusy(true);
    try { await onSave(values); }
    catch (failure) { setError(failure); }
    finally { setBusy(false); }
  }
  return <form className="edit-form" onSubmit={submit} noValidate>
    <fieldset disabled={busy}>
      <div className="form-grid">{fields.map((field) => {
        const { name, label: fieldLabel, type = 'text', options = [], help: helpText, ...rest } = field;
        // Yardım metni, formdaki güncel değerlere göre de üretilebilir.
        const help = typeof helpText === 'function' ? helpText(values) : helpText;
        if (type === 'textarea') return <label key={name} className="field"><span>{fieldLabel}</span><textarea rows={3} value={values[name]} onChange={(e) => change(name, e.target.value)} {...rest}/>{help && <small>{help}</small>}</label>;
        return <label key={name} className="field"><span>{fieldLabel}</span>{type === 'select' ? <select value={values[name]} onChange={(e) => change(name, e.target.value)} {...rest}><option value="">Seçiniz</option>{options.map((option) => <option key={option.id} value={option.id}>{option.name}</option>)}</select> : <input type={type} value={values[name]} onChange={(e) => change(name, e.target.value)} {...rest}/>} {help && <small>{help}</small>}</label>;
      })}</div>
      <ErrorMessage error={error} />
      <div className="form-actions"><button className="button primary" type="submit">{busy ? 'Bekleyin…' : label}</button>{onCancel && <button className="button secondary" type="button" onClick={onCancel}>Vazgeç</button>}</div>
    </fieldset>
  </form>;
}
