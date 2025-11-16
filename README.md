# StatQuest_prototype3
# code for tables:
CREATE TABLE scores (
    id INT AUTO_INCREMENT PRIMARY KEY,
    time_taken FLOAT NOT NULL,
    health_left INT NOT NULL,
    correct_answers INT NOT NULL,
    total_score INT NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

