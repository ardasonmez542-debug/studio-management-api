// Bütün formlar bunu kullanır. Sayfa alanların listesini (fields) ve kaydetme işini (onSave) verir.
import { useState } from 'react';
import { ApiError } from '../api.js';
import { ErrorMessage } from './Feedback.jsx';

function Field({ field, values, onChange }) {
  const { name, label, type = 'text', options = [], help, ...rules } = field;
  const inputProps = {
    ...rules, // required, min, maxLength gibi kurallar
    value: values[name],
    onChange: (event) => onChange(name, event.target.value),
  };

  let input = <input type={type} {...inputProps} />;
  if (type === 'textarea') input = <textarea rows={3} {...inputProps} />;
  if (type === 'select') {
    input = (
      <select {...inputProps}>
        <option value="">Seçiniz</option>
        {options.map((option) => <option key={option.id} value={option.id}>{option.name}</option>)}
      </select>
    );
  }
  // Yardım metni sabit olabilir veya formdaki değerlere göre hesaplanabilir.
  const helpText = typeof help === 'function' ? help(values) : help;

  return (
    <label className="field">
      <span>{label}</span>
      {input}
      {helpText && <small>{helpText}</small>}
    </label>
  );
}

export default function EditForm({ initial, fields, onSave, label = 'Kaydet' }) {
  const [values, setValues] = useState(initial);
  const [error, setError] = useState(null);
  const [busy, setBusy] = useState(false);

  function change(name, value) {
    setValues((old) => ({ ...old, [name]: value }));
    setError(null);
  }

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
      setError(new ApiError('Ad en az 2 karakter olmalıdır; yalnızca boşluk olamaz.', 400));
      return;
    }

    setBusy(true);
    try {
      await onSave(values);
    } catch (failure) {
      setError(failure);
    } finally {
      setBusy(false);
    }
  }

  return (
    <form className="edit-form" onSubmit={submit} noValidate>
      <fieldset disabled={busy}>
        <div className="form-grid">
          {fields.map((field) => <Field key={field.name} field={field} values={values} onChange={change} />)}
        </div>
        <ErrorMessage error={error} />
        <div className="form-actions">
          <button className="button primary" type="submit">{busy ? 'Bekleyin…' : label}</button>
        </div>
      </fieldset>
    </form>
  );
}
