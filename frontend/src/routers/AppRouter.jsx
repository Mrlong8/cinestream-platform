import { BrowserRouter, Route, Routes } from "react-router-dom"
import MainLayout from "../layouts/MainLayout";
import HomePage from "../pages/public/HomePage";
import MovieDetailPage from "../pages/public/MovieDetailPage";
import VipPlansPage from "../pages/public/VipPlansPage";
import WatchPage from "../pages/public/WatchPage";
import ShowtimePage from "../pages/booking/ShowtimePage";


const AppRouter = () => {
    return (
        <BrowserRouter>
            <Routes>
                <Route element={<MainLayout />}>
                    <Route path="/" element={<HomePage />} />
                    <Route path="/movie/:id" element={<MovieDetailPage />} />
                    <Route path="/watch/:id" element={<WatchPage />} />
                    <Route path="/vip-plans" element={<VipPlansPage />} />
                    <Route path="/showtimes" element={<ShowtimePage />} />
                </Route>
            </Routes>
        </BrowserRouter>
    )
}

export default AppRouter