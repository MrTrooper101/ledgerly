import { useEffect, useState } from 'react';
import { apiClient } from '../api/client.js';

const WAKEUP_DELAY_MS = 5000;

export function ServerWakeupNotice() {
  const [isWakingUp, setIsWakingUp] = useState(false);

  useEffect(() => {
    let isComplete = false;
    const timeoutId = window.setTimeout(() => {
      if (!isComplete) {
        setIsWakingUp(true);
      }
    }, WAKEUP_DELAY_MS);

    apiClient
      .get('/api/v1/health')
      .catch(() => undefined)
      .finally(() => {
        isComplete = true;
        window.clearTimeout(timeoutId);
        setIsWakingUp(false);
      });

    return () => window.clearTimeout(timeoutId);
  }, []);

  if (!isWakingUp) {
    return null;
  }

  return (
    <p className="server-wakeup" role="status">
      Server is waking up, please wait...
    </p>
  );
}
