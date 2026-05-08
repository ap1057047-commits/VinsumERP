type ActionButtonProps = {
  label: string;
  color: string; // tailwind bg color class
  onClick: () => void;
  disabled?: boolean;
  loading?: boolean;
  className?: string;
  title?: string;
};

export const ActionButton = ({
  label,
  color,
  onClick,
  disabled = false,
  loading = false,
  className = "",
  title,
}: ActionButtonProps) => {
  const isDisabled = disabled || loading;

  return (
    <button
      onClick={!isDisabled ? onClick : undefined}
      disabled={isDisabled}
      title={title}
      className={`${className} 
        text-white px-4 py-2 text-sm rounded
        flex items-center justify-center
        transition-all duration-200
        ${
          isDisabled
            ? "bg-gray-400 cursor-not-allowed"
            : `${color} hover:opacity-90`
        }
      `}
    >
      {label}
    </button>
  );
};
