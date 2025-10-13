import {createContext, useState} from "react";

export const LanguageContext = createContext();

export const LanguageProvider = ({ children }) => {
    const [language, setLanguage] = useState(localStorage.getItem("language" || "ru"));
    
    console.log(language);
    
    const changeLanguage = (lan) => {
        setLanguage(lan);
        localStorage.setItem("language", lan);
    }

    return (
        <LanguageContext.Provider value={{ language, changeLanguage }}>
            {children}
        </LanguageContext.Provider>
    );
}