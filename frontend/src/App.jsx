import './App.css'
import Home from "./pages/Home.jsx";
import {createBrowserRouter, RouterProvider} from "react-router-dom";
import News from "./pages/News.jsx";
import Login from "./pages/Login.jsx";
import {LanguageProvider} from "../contexts/LanguageContext.jsx";
import NewsDetails from "./pages/NewsDetails.jsx";

const router = createBrowserRouter([
    { path: "/", element: <Home /> },
    { path: "/news", element: <News /> },
    { path: "/news/:id", element: <NewsDetails /> },
    { path: "/login", element: <Login /> },
]);
export default function App() {

    return (
        <LanguageProvider>
            <RouterProvider router={router} />
        </LanguageProvider>
    );
}
