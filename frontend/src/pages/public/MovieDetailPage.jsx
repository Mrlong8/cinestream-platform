import { useParams } from "react-router-dom";

const MovieDetailPage = () => {
    const { id } = useParams();

    return (
        <section className="movie-detail-page">
            <h1>Chi tiết phim</h1>
            <p>Mã phim: {id}</p>
        </section>
    );
};

export default MovieDetailPage;
