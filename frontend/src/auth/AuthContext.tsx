import { useEffect, useState, type ReactNode } from 'react';
import { apiClient } from '../api/client.js';
import { AuthContext, type AuthUser } from './AuthContextValue';

const TOKEN_KEY = 'ledgerly_token';

interface LoginResponse {
  token: string;
  expiresAt: string;
  user: AuthUser;
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [token, setToken] = useState<string | null>(() => localStorage.getItem(TOKEN_KEY));
  const [user, setUser] = useState<AuthUser | null>(null);
  const [isLoading, setIsLoading] = useState(() => Boolean(localStorage.getItem(TOKEN_KEY)));

  useEffect(() => {
    if (!token) {
      return;
    }

    apiClient
      .get<AuthUser>('/api/v1/auth/me')
      .then(({ data }) => setUser(data))
      .catch(() => {
        localStorage.removeItem(TOKEN_KEY);
        setToken(null);
        setUser(null);
      })
      .finally(() => setIsLoading(false));
  }, [token]);

  async function login(email: string, password: string) {
    const { data } = await apiClient.post<LoginResponse>('/api/v1/auth/login', {
      email,
      password,
    });
    localStorage.setItem(TOKEN_KEY, data.token);
    setToken(data.token);
    setUser(data.user);
  }

  async function register(displayName: string, email: string, password: string) {
    await apiClient.post('/api/v1/auth/register', { displayName, email, password });
    await login(email, password);
  }

  function logout() {
    localStorage.removeItem(TOKEN_KEY);
    setToken(null);
    setUser(null);
  }

  return (
    <AuthContext.Provider value={{ user, token, isLoading, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  );
}
