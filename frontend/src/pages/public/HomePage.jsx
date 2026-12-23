import HeroSlider from "../../components/movie/HeroSlider";
import GenreBar from "../../components/movie/GenreBar";
import MovieCard from "../../components/movie/MovieCard";
import TopRanking from "../../components/movie/TopRanking";
import "../../styles/page/HomePage.scss";

import { MOCK_MOVIES } from "../../utils/constants";

// Trang chủ ghép các khối banner, thể loại, danh sách phim và bảng xếp hạng
const HomePage = () => {
    return (
        <div className="home-page">
            <HeroSlider />

            <div className="home-container">
                <GenreBar />

                <section className="home-main-grid">
                    <div className="movies-section">
                        <h2 className="section-title">Phim Mới Cập Nhật</h2>
                        <div className="movie-grid">
                           {MOCK_MOVIES.map((movie) => (
                                <MovieCard key={movie.id} movie={movie} />
                            ))}
                        </div>
                    </div>

                    <aside className="ranking-section">
                        <TopRanking />
                    </aside>
                </section>
            </div>
        </div>
    );
};

export default HomePage;