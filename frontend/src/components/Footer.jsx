import {useContext} from "react";
import {LanguageContext} from "../../contexts/LanguageContext.jsx";
import {en} from "../locales/en.js";
import {ru} from "../locales/ru.js";

export default function Footer() {
    const {language} = useContext(LanguageContext);
    const text = language === "en" ? en : ru;
    
    return (
        <footer className="fixed bottom-0 left-0 right-0 z-10 bg-[#2C2C2C] shadow-md flex justify-center items-center py-4 px-6 border-t border-[#444444] text-white">
            {text.footerText}
        </footer>
    )
}