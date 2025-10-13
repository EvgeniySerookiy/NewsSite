import Header from "../components/Header.jsx";

export default function News(){
    return (
        <main className="p-6 pt-20">
            <h1>Добро пожаловать на Все новости!</h1>
            {/* Здесь будет логика загрузки новостей с помощью fetch, которую мы обсуждали ранее */}
            <Header />
        </main>
    );
}