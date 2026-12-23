import { Link } from "react-router-dom";
import { MOCK_MOVIES } from "../../utils/constants";
import "../../styles/components/movie/TopRanking.scss";

const EXTRA_RANKING_ITEM = {
    id: 5,
    title: "Phàm Nhân Tu Tiên",
    subText: "Tập 205 [4K]",
    posterUrl: "https://picsum.photos/300/420?random=5",
};

// Hiển thị bảng xếp hạng phim nổi bật ở cột bên phải
const TopRanking = () => {
    const rankingList = [...MOCK_MOVIES, EXTRA_RANKING_ITEM];

    return (
        <div className="top-ranking">
            <div className="ranking-header">
                <h2>Bảng Xếp Hạng</h2>
            </div>

            <div className="ranking-list">
                {rankingList.map((movie, index) => {
                    const rank = index + 1;
                    return (
                        <Link key={movie.id} to={`/movie/${movie.id}`} className="ranking-item">
                            <span className={`ranking-number ${rank <= 3 ? `top-${rank}` : ""}`}>
                                {rank}
                            </span>
                            <img src={movie.posterUrl} alt={movie.title} className="ranking-thumb" />
                            <div className="ranking-info">
                                <span className="ranking-title">{movie.title}</span>
                                <span className="ranking-sub">{movie.subText}</span>
                            </div>
                        </Link>
                    );
                })}
            </div>
        </div>
    );
};

export default TopRanking;
