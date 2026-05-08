type NoDataProps = {
    message?: string;
    description?: string;
    className?: string;
};

export const NoData = ({
    message = "No data found",
    description,
    className = "",
}: NoDataProps) => {
    return (
        <div
            className={`flex flex-col items-center justify-center py-10 text-center ${className}`}
        >
            {/* Icon */}
            <svg
                className="w-10 h-10 text-gray-400 mb-3"
                fill="none"
                stroke="currentColor"
                strokeWidth="1.5"
                viewBox="0 0 24 24"
            >
                <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    d="M9 13h6m-6 4h6m-7 4h8a2 2 0 002-2V5a2 2 0 00-2-2H9l-4 4v14a2 2 0 002 2z"
                />
            </svg>

            {/* Message */}
            <p className="text-sm font-medium text-gray-600">
                {message}
            </p>

            {/* Optional description */}
            {description && (
                <p className="text-xs text-gray-500 mt-1">
                    {description}
                </p>
            )}
        </div>
    );
};
