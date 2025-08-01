import React from 'react';
import { Cpu, MemoryStick, HardDrive, Thermometer } from 'lucide-react';

interface StatCardProps {
  icon: React.ReactNode;
  label: string;
  value: string;
  status: 'good' | 'warning' | 'critical';
}

const StatCard: React.FC<StatCardProps> = ({ icon, label, value, status }) => {
  const statusColors = {
    good: 'text-green-400',
    warning: 'text-yellow-400',
    critical: 'text-red-400'
  };

  return (
    <div className="glass glass-hover rounded-xl p-4">
      <div className="flex items-center space-x-3">
        <div className={`${statusColors[status]}`}>
          {icon}
        </div>
        <div>
          <p className="text-sm text-gray-400">{label}</p>
          <p className={`font-semibold ${statusColors[status]}`}>{value}</p>
        </div>
      </div>
    </div>
  );
};

export const SystemStats: React.FC = () => {
  return (
    <div className="grid grid-cols-2 lg:grid-cols-4 gap-4">
      <StatCard
        icon={<Cpu size={20} />}
        label="CPU Usage"
        value="23%"
        status="good"
      />
      <StatCard
        icon={<MemoryStick size={20} />}
        label="RAM Usage"
        value="67%"
        status="warning"
      />
      <StatCard
        icon={<HardDrive size={20} />}
        label="Disk Usage"
        value="89%"
        status="critical"
      />
      <StatCard
        icon={<Thermometer size={20} />}
        label="Temperature"
        value="52°C"
        status="good"
      />
    </div>
  );
};