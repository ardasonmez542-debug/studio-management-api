// Sayfanın verisini API'den getirir: { data, error, loading, reload }
import { useEffect, useState } from 'react';

const EMPTY = { load: null, data: null, error: null };

export default function useResource(load) {
  // Sonucun yanında onu getiren "load" da saklanır; ay veya hafta değişince eski sonuç gösterilmez.
  const [result, setResult] = useState(EMPTY);
  const [version, setVersion] = useState(0);

  useEffect(() => {
    const controller = new AbortController();
    const save = (data, error) => {
      if (!controller.signal.aborted) setResult({ load, data, error });
    };

    load({ signal: controller.signal })
      .then((data) => save(data, null))
      .catch((error) => save(null, error));

    // Sayfadan çıkınca yarım kalan istek iptal edilir.
    return () => controller.abort();
  }, [load, version]);

  function reload() {
    // Hatadan sonra yeniden "yükleniyor" yazısı çıkar; normal yenilemede eski veri ekranda kalır.
    if (result.error) setResult(EMPTY);
    setVersion((old) => old + 1);
  }

  const loading = result.load !== load;
  return {
    data: loading ? null : result.data,
    error: loading ? null : result.error,
    loading,
    reload,
  };
}
