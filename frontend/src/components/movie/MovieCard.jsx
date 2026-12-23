import { Link } from "react-router-dom";
import "../../styles/components/movie/MovieCard.scss";

// Hiển thị một thẻ phim gồm ảnh bìa, nhãn trạng thái và tên phim
const MovieCard = ({ movie }) => {
    return (
        <Link to={`/movie/${movie.id}`} className="movie-card">
            <div className="movie-poster">
                <img src={movie.posterUrl} alt={movie.title} loading="lazy" />
                {movie.badge && <span className="movie-badge">{movie.badge}</span>}
            </div>
            <div className="movie-info">
                <h3 className="movie-title">{movie.title}</h3>
                <p className="movie-sub">{movie.subText}</p>
            </div>
        </Link>
    );
};

export default MovieCard;