// Paketler, Eğitmenler, Salonlar ve Ders Türleri sayfaları. Farkları catalogs.jsx dosyasındadır.
import { useState } from 'react';
import useResource from '../hooks/useResource.js';
import { ErrorMessage, PageHeading, Resource } from '../components/Feedback.jsx';
import ConfirmButton from '../components/ConfirmButton.jsx';
import Drawer from '../components/Drawer.jsx';
import EditForm from '../components/EditForm.jsx';
import Icon from '../components/Icon.jsx';
import { notify } from '../components/Notice.jsx';
import { setPlanActive } from '../services/catalog.service.js';
import { catalogs } from './catalogs.jsx';

export default function CatalogPage({ kind }) {
  const { title, singular, service, blank, fields, columns, toBody } = catalogs[kind];
  const items = useResource(service.list);
  const [editing, setEditing] = useState(null); // formda açık olan kayıt; yeni kayıtta id yoktur
  const [error, setError] = useState(null);

  function finish(message) {
    setEditing(null);
    setError(null);
    notify(message);
    items.reload();
  }

  async function run(work, message) {
    try {
      await work();
      finish(message);
    } catch (failure) {
      setError(failure);
    }
  }

  async function save(values) {
    if (editing.id) await service.update(editing.id, toBody(values));
    else await service.create(toBody(values));
    finish('Kaydedildi.');
  }

  // Paket silinmez, satışa kapatılır; diğerleri kullanılmıyorsa silinir.
  function showLastAction(item) {
    if (kind === 'plans') {
      const message = item.isActive ? 'Paket satışa kapatıldı.' : 'Paket satışa açıldı.';
      return (
        <button type="button" className="button quiet" onClick={() => run(() => setPlanActive(item.id, !item.isActive), message)}>
          {item.isActive ? 'Satışa kapat' : 'Satışa aç'}
        </button>
      );
    }
    return (
      <ConfirmButton className="button quiet" question="Silinsin mi?" onConfirm={() => run(() => service.remove(item.id), `${item.name} silindi.`)}>
        Sil
      </ConfirmButton>
    );
  }

  return (
    <>
      <PageHeading title={title}>
        <button type="button" className="button primary" onClick={() => setEditing(blank)}>
          <Icon name="plus" />Yeni {singular}
        </button>
      </PageHeading>
      <ErrorMessage error={error} />

      <Resource resource={items} empty={`İlk kaydı Yeni ${singular} düğmesiyle ekleyin.`}>
        {(list) => (
          <div className="table-panel">
            <table className="stack-table">
              <thead>
                <tr>
                  <th>Ad</th>
                  {columns.map((column) => <th key={column.label}>{column.label}</th>)}
                  <th><span className="visually-hidden">İşlem</span></th>
                </tr>
              </thead>
              <tbody>
                {list.map((item) => (
                  <tr key={item.id}>
                    <td><strong>{item.name}</strong></td>
                    {columns.map((column) => <td key={column.label} data-label={column.label}>{column.show(item)}</td>)}
                    <td className="actions">
                      <button type="button" className="button secondary" onClick={() => setEditing(item)}>
                        Düzenle<span className="visually-hidden"> {item.name}</span>
                      </button>
                      {showLastAction(item)}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </Resource>

      {editing && (
        <Drawer title={editing.id ? editing.name : `Yeni ${singular}`} onClose={() => setEditing(null)}>
          <EditForm initial={editing} fields={fields} onSave={save} />
        </Drawer>
      )}
    </>
  );
}
