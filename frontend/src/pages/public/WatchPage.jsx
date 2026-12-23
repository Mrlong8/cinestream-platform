import { useParams } from "react-router-dom";

const WatchPage = () => {
    const { id } = useParams();

    return (
        <section className="watch-page">
            <h1>Xem phim</h1>
            <p>Đang phát phim mã: {id}</p>
        </section>
    );
};

export default WatchPage;
