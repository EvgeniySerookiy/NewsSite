import Header from "../components/Header.jsx";
import Footer from "../components/Footer.jsx";
import {useContext, useEffect, useState} from "react";
import {LanguageContext} from "../../contexts/LanguageContext.jsx";
import {en} from "../locales/en.js";
import {ru} from "../locales/ru.js";
import Card from "../components/Card.jsx";

export default function Home() {
    const count = 2;
    const {language} = useContext(LanguageContext);
    const text = language === "en" ? en : ru;
    const [latestNews, setLatestNews] = useState([]);

    useEffect(() => {
        const fetchLatestNews = async () => {
            const response = await fetch(`http://localhost:5033/NewsRead/latest?count=${count}`);
            const data = await response.json();
            setLatestNews(data);
            console.log(data);
        }
        
        fetchLatestNews();
    }, [])

    const getTranslation = (newsItem) => {
        return newsItem.translations?.find(
            t => t.language?.toLowerCase() === language.toLowerCase()
        ) || newsItem.translations?.[0];
    };
    
    return (
        <>
            <Header/>
            <div className="max-w-[1000px] mx-auto p-5 my-[57px]">
                <h1 className="text-xl font-semibold my-6 text-white text-left">
                    {text.homeTitle}
                </h1>
                <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 md:grid-cols-3">
                    {latestNews.map((newsItem) => {
                        const translation = getTranslation(newsItem);
                        return (
                            <Card
                                key={newsItem.id}
                                image={newsItem.imageUrl}
                                title={translation.title}
                                subtitle={translation.subtitle}
                                id={newsItem.id}
                            />
                        );
                    })}
                </div>
            </div>
            <Footer/>
        </>
    );
} 