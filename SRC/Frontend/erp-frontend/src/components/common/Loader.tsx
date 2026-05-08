import React from "react";

type LoaderProps = {
    size?: number; // px
    alt?: string;
};

const Loader: React.FC<LoaderProps> = ({
    size = 300,
    alt = "Loading...",
}) => {
    return (
        <div className="flex items-center justify-center">
            <img
                src="/loader.gif"
                alt={alt}
                width={size}
                height={size}
            />
        </div>
    );
};

export default Loader;
