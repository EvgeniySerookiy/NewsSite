import {NavLink} from "react-router-dom";
import { ru } from "../locales/ru";
import { en } from "../locales/en";
import {useContext} from "react";
import {LanguageContext} from "../../contexts/LanguageContext.jsx";
import NavItem from "./header/NavItem.jsx";



export default function Header() {
    const {language, changeLanguage} = useContext(LanguageContext);
    const text = language === "en" ? en : ru;
    return (
        <header
            className="z-11 fixed top-0 left-0 right-0 bg-[#2C2C2C] flex justify-between items-center py-4 px-6 border-b border-[#444444]">
            <nav className="flex items-center justify-between gap-3">
                <NavItem to="/">{text.home}</NavItem>
                <NavItem to="/news">{text.news}</NavItem>
                <NavItem to="/login">{text.login}</NavItem>
            </nav>
            <select value={language}
                    onChange={(e) => changeLanguage(e.target.value)}>
                <option value="ru">RU</option>
                <option value="en">EN</option>
            </select>
        </header>
    );
}