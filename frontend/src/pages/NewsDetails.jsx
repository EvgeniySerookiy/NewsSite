import { useParams } from "react-router-dom";
import Header from "../components/Header.jsx";
import Footer from "../components/Footer.jsx";

export default function NewsDetails() {
    const { id } = useParams();

    return (
        <>
            <Header/>
                <div className="max-w-[800px] mx-auto p-5 my-[57px]">
                    <h1>Новость #{id}</h1>
                    {/* Здесь ты можешь загрузить новость по id и отобразить её */}
                </div>
            <Footer/>
        </>
    );
}