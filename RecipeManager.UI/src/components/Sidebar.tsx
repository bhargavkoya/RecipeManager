import React from 'react';
import { NavLink } from 'react-router-dom';
import { LayoutDashboard, Heart, PlusCircle, LogOut, UtensilsCrossed } from 'lucide-react';
import { useAuth } from '../context/AuthContext';

const Sidebar: React.FC = () => {
  const { logout, user } = useAuth();

  return (
    <div className="w-64 h-screen bg-gray-950 border-r border-gray-800 flex flex-col fixed left-0 top-0">
      <div className="p-8 flex items-center gap-3">
        <div className="w-10 h-10 bg-blue-600 rounded-xl flex items-center justify-center shadow-lg shadow-blue-500/20">
          <UtensilsCrossed className="text-white" size={24} />
        </div>
        <span className="text-xl font-black text-white uppercase tracking-tighter">Recipe<span className="text-blue-500">Hub</span></span>
      </div>

      <nav className="flex-grow px-4 space-y-2 mt-8">
        <SidebarItem to="/" icon={<LayoutDashboard size={20} />} label="Dashboard" />
        <SidebarItem to="/favorites" icon={<Heart size={20} />} label="Favorites" />
        <SidebarItem to="/create" icon={<PlusCircle size={20} />} label="New Recipe" />
      </nav>

      <div className="p-4 border-t border-gray-900 bg-gray-950/50">
        <div className="flex items-center gap-3 p-3 mb-4">
          <div className="w-10 h-10 bg-gray-800 rounded-full flex items-center justify-center font-bold text-white uppercase">
            {user?.userName.substring(0, 1)}
          </div>
          <div className="overflow-hidden">
            <p className="text-sm font-bold text-white truncate uppercase tracking-tighter">{user?.userName}</p>
            <p className="text-[10px] text-gray-500 font-medium uppercase truncate">Culinary master</p>
          </div>
        </div>
        <button 
          onClick={logout}
          className="w-full flex items-center gap-3 px-4 py-3 text-gray-400 hover:text-white hover:bg-red-500/10 hover:text-red-500 rounded-xl transition-all font-bold text-sm uppercase tracking-widest"
        >
          <LogOut size={18} />
          Logout
        </button>
      </div>
    </div>
  );
};

const SidebarItem: React.FC<{ to: string; icon: React.ReactNode; label: string }> = ({ to, icon, label }) => (
  <NavLink 
    to={to}
    className={({ isActive }) => `
      flex items-center gap-4 px-4 py-4 rounded-2xl transition-all font-black uppercase text-xs tracking-widest
      ${isActive 
        ? 'bg-blue-600/10 text-blue-500 border border-blue-500/20 shadow-[0_0_20px_rgba(59,130,246,0.1)]' 
        : 'text-gray-500 hover:text-gray-300 hover:bg-gray-800/50'
      }
    `}
  >
    {icon}
    {label}
  </NavLink>
);

export default Sidebar;
