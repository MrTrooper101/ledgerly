const apiUrl = import.meta.env.VITE_API_URL;

export async function getHealth(): Promise<string> {
  if (!apiUrl) {
    throw new Error('VITE_API_URL is not set.');
  }

  const response = await fetch(`${apiUrl.replace(/\/$/, '')}/api/v1/health`);
  if (!response.ok) {
    throw new Error(`Health request failed with status ${response.status}.`);
  }

  return response.text();
}
