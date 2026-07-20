import { Link } from 'react-router-dom';
import { FiHome } from 'react-icons/fi';

const NotFound = () => {
  return (
    <div style={{
      display: 'flex',
      flexDirection: 'column',
      alignItems: 'center',
      justifyContent: 'center',
      height: '100vh',
      backgroundColor: 'var(--bg-main)',
      textAlign: 'center',
      padding: '2rem'
    }}>
      <h1 style={{ fontSize: '6rem', fontWeight: 800, color: 'var(--primary-600)', margin: 0, lineHeight: 1 }}>404</h1>
      <h2 style={{ fontSize: '2rem', fontWeight: 600, color: 'var(--text-main)', margin: '1rem 0' }}>Page Not Found</h2>
      <p style={{ color: 'var(--text-muted)', marginBottom: '2rem', maxWidth: '400px' }}>
        The page you are looking for doesn't exist or has been moved.
      </p>
      <Link to="/" style={{
        display: 'flex',
        alignItems: 'center',
        gap: '0.5rem',
        backgroundColor: 'var(--primary-600)',
        color: 'white',
        padding: '0.75rem 1.5rem',
        borderRadius: 'var(--radius-md)',
        fontWeight: 600,
        transition: 'background-color 0.2s'
      }}>
        <FiHome /> Back to Dashboard
      </Link>
    </div>
  );
};

export default NotFound;
