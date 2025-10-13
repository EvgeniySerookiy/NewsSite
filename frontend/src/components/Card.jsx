import {useNavigate} from "react-router-dom";

export default function Card({image, title, subtitle, id}) {
    const navigate = useNavigate();
    
    return (
        <div
            className="w-auto h-auto bg-[#2C2C2C] rounded-lg border border-[#444444] flex flex-col transition-all duration-300 hover:border-gray-400 cursor-pointer overflow-hidden relative"
            onClick={() => navigate(`/news/${id}`)}
        >
            <div className="w-full h-[180px] bg-[#141414] flex items-center justify-center rounded-t-lg overflow-hidden">
                {image ? (
                    <img src={image} alt={title} className="w-full h-full object-cover" />
                ) : (
                    <svg
                        xmlns="http://www.w3.org/2000/svg"
                        className="h-12 w-12 text-[#444444]"
                        fill="none"
                        viewBox="0 0 24 24"
                        stroke="currentColor"
                    >
                        <path
                            strokeLinecap="round"
                            strokeLinejoin="round"
                            strokeWidth={2}
                            d="M4 6a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2H6a2 2 0 01-2-2V6zM14 6a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2h-2a2 2 0 01-2-2V6zM4 16a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2H6a2 2 0 01-2-2v-2zM14 16a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2h-2a2 2 0 01-2-2v-2z"
                        />
                    </svg>
                )}
            </div>

            <div className="p-2 m-1">
                <h3 className="text-white text-base font-semibold truncate">{title}</h3>
                <p className="text-gray-400 text-sm line-clamp-2">{subtitle}</p>
            </div>
        </div>
    );
}