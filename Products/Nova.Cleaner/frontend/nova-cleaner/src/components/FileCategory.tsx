import React from 'react';
import { Trash2, File, Folder, HardDrive } from 'lucide-react';

interface FileCategoryProps {
  name: string;
  size: string;
  count: number;
  icon: 'trash' | 'file' | 'folder' | 'drive';
  color: string;
  onClick?: () => void;
}

export const FileCategory: React.FC<FileCategoryProps> = ({
  name,
  size,
  count,
  icon,
  color,
  onClick
}) => {
  const iconMap = {
    trash: Trash2,
    file: File,
    folder: Folder,
    drive: HardDrive
  };

  const IconComponent = iconMap[icon];

  return (
    <div 
      className="glass glass-hover rounded-xl p-4 cursor-pointer group"
      onClick={onClick}
    >
      <div className="flex items-center justify-between">
        <div className="flex items-center space-x-3">
          <div 
            className="p-2 rounded-lg"
            style={{ backgroundColor: `${color}20` }}
          >
            <IconComponent 
              size={20} 
              style={{ color }}
              className="group-hover:scale-110 transition-transform duration-200"
            />
          </div>
          <div>
            <h3 className="font-medium text-white">{name}</h3>
            <p className="text-sm text-gray-400">{count} items</p>
          </div>
        </div>
        <div className="text-right">
          <p className="font-semibold text-white">{size}</p>
          <div 
            className="w-16 h-1 rounded-full mt-1 opacity-50"
            style={{ backgroundColor: color }}
          />
        </div>
      </div>
    </div>
  );
};