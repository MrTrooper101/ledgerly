import { Navigate, Outlet } from 'react-router-dom';
import { useAuth } from '../auth/useAuth';

export function ProtectedRoute() {
  const { isLoading, user } = useAuth();

  if (isLoading) {
    return <main className="page-status">Loading your account...</main>;
  }
  if (!user) {
    return <Navigate to="/login" replace />;
  }

  return (
    <>
      <header className="app-topbar">
        <span className="app-brand">Ledgerly</span>
        <div className="app-user">
          <span>{user.displayName}</span>
          <LogoutButton />
        </div>
      </header>
      <main className="app-content">
        <Outlet />
      </main>
    </>
  );
}

function LogoutButton() {
  const { logout } = useAuth();
  return <button type="button" onClick={logout}>Logout</button>;
}
