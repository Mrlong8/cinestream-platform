import { useState } from "react";
import "../../styles/components/movie/GenreBar.scss";

const DEMO_GENRES = [
    { id: "chinh-kich", name: "Chính Kịch", count: "12.156 phim", gradient: "linear-gradient(135deg, #b91c1c, #7f1d1d)" },
    { id: "tam-ly", name: "Tâm Lý", count: "8.125 phim", gradient: "linear-gradient(135deg, #0f766e, #134e4a)" },
    { id: "hanh-dong", name: "Hành Động", count: "7.992 phim", gradient: "linear-gradient(135deg, #6d28d9, #3b0764)" },
    { id: "hai-huoc", name: "Hài Hước", count: "6.767 phim", gradient: "linear-gradient(135deg, #0284c7, #1e3a8a)" },
    { id: "phieu-luu", name: "Phiêu Lưu", count: "6.017 phim", gradient: "linear-gradient(135deg, #ea580c, #9a3412)" },
    { id: "tinh-cam", name: "Tình Cảm", count: "5.221 phim", gradient: "linear-gradient(135deg, #047857, #064e3b)" },
    { id: "vien-tuong", name: "Viễn Tưởng", count: "4.153 phim", gradient: "linear-gradient(135deg, #7e22ce, #4c1d95)" },
];

// Thanh chọn thể loại nhanh theo phong cách thẻ gradient
const GenreBar = () => {
    const [selectedGenre, setSelectedGenre] = useState(null);

    return (
        <section className="genre-section">
            <div className="genre-header">
                <h2>Bạn đang quan tâm gì?</h2>
            </div>

            <div className="genre-grid">
                {DEMO_GENRES.map((genre) => (
                    <button
                        key={genre.id}
                        type="button"
                        className={`genre-card ${selectedGenre === genre.id ? "active" : ""}`}
                        style={{ background: genre.gradient }}
                        onClick={() => setSelectedGenre(selectedGenre === genre.id ? null : genre.id)}
                    >
                        <span className="genre-count">{genre.count}</span>
                        <div className="genre-info">
                            <span className="genre-name">{genre.name}</span>
                            <span className="genre-cta">Khám phá ›</span>
                        </div>
                    </button>
                ))}
            </div>
        </section>
    );
};

export default GenreBar;
