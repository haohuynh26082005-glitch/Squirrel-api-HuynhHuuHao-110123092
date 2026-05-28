package com.squirrel;

import static org.junit.Assert.assertEquals;
import org.junit.Test;

public class AppTest {

    @Test
    public void testCoNghiem() {
        // Trường hợp a != 0 (Ví dụ: 2x + 4 = 0) -> Kết quả phải trả về "CN"
        assertEquals("CN", App.giaiPhuongTrinhBac1(2, 4));
    }

    @Test
    public void testVoSoNghiem() {
        // Trường hợp a = 0 và b = 0 (0x + 0 = 0) -> Kết quả phải trả về "VSN"
        assertEquals("VSN", App.giaiPhuongTrinhBac1(0, 0));
    }

    @Test
    public void testVoNghiem() {
        // Trường hợp a = 0 và b != 0 (0x + 3 = 0) -> Kết quả phải trả về "VN"
        assertEquals("VN", App.giaiPhuongTrinhBac1(0, 3));
    }
}