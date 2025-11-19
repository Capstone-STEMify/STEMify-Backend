# Giải Thích Ý Nghĩa Các File Trong Graph Reasoning Engine

## Tổng Quan

Hệ thống Graph Reasoning Engine được tổ chức thành 16 file, mỗi file có một vai trò cụ thể. Dưới đây là giải thích chi tiết từng file.

---

## 📁 Thư Mục Gốc: `app/core/reasoning/`

### 1. `__init__.py` - File Khởi Tạo Module
**Ý nghĩa**: File này định nghĩa những gì được export ra ngoài khi import module `reasoning`

**Nội dung chính**:
- Export `GraphReasoningOrchestrator` (class chính để sử dụng)
- Export `create_reasoning_orchestrator` (hàm factory để tạo orchestrator)
- Export các models (ReasoningPlan, CausalFinding, EvidencePack, ReasoningResult)

**Tại sao cần**: Khi người dùng viết `from app.core.reasoning import create_reasoning_orchestrator`, Python sẽ biết lấy từ đâu.

---

### 2. `models.py` - Định Nghĩa Cấu Trúc Dữ Liệu
**Ý nghĩa**: Chứa tất cả các class định nghĩa cấu trúc dữ liệu (data models) được sử dụng trong hệ thống

**Các class chính**:
- `Entity`: Đại diện cho một thực thể (học sinh, lớp, chủ đề...)
- `Constraint`: Đại diện cho ràng buộc (thời gian, ngưỡng điểm...)
- `ReasoningPlan`: Kế hoạch thực thi reasoning
- `GraphNode`: Node trong graph với ID, type, properties
- `GraphPath`: Đường đi giữa các nodes (relationship)
- `TextEvidence`: Bằng chứng từ text search
- `CausalFinding`: Kết quả phân tích nhân quả
- `EvidencePack`: Tập hợp tất cả bằng chứng
- `ReasoningResult`: Kết quả cuối cùng (output contract)

**Tại sao cần**: Đảm bảo type safety, dễ hiểu cấu trúc dữ liệu, dễ serialize sang JSON.

---

### 3. `tools.py` - Định Nghĩa Interface Cho Tools
**Ý nghĩa**: Định nghĩa các abstract base classes (interfaces) cho các công cụ được sử dụng

**Các interface**:
- `GraphTool`: Interface cho graph database operations (query Cypher)
- `VectorTool`: Interface cho vector search (tìm kiếm semantic)
- `RerankTool`: Interface cho reranking (sắp xếp lại kết quả)
- `MathTool`: Interface cho thống kê (correlation, mean, trend...)
- `ClockTool`: Interface cho time operations (lấy timestamp)

**Tại sao cần**: 
- Dependency Inversion Principle: Minions phụ thuộc vào abstractions, không phụ thuộc vào implementation cụ thể
- Dễ test: Có thể mock các tools
- Dễ thay đổi: Có thể đổi Neo4j sang graph database khác mà không cần sửa minions

---

### 4. `tool_implementations.py` - Triển Khai Cụ Thể Của Tools
**Ý nghĩa**: Các class triển khai cụ thể các interfaces trong `tools.py`

**Các implementation**:
- `GraphToolImpl`: Sử dụng `GraphClient` để query Neo4j
- `VectorToolImpl`: Sử dụng `QdrantProvider` và `EmbeddingPipeline` để search
- `RerankToolImpl`: Sử dụng `BaseReranker` để rerank documents
- `MathToolImpl`: Sử dụng thư viện `statistics` để tính toán
- `ClockToolImpl`: Sử dụng `datetime` để lấy timestamp

**Tại sao cần**: Kết nối interfaces với các service thực tế trong codebase.

---

### 5. `orchestrator.py` - Điều Phối Viên Chính
**Ý nghĩa**: Class chính điều phối toàn bộ quá trình reasoning, chạy các minions theo thứ tự

**Chức năng chính**:
- Khởi tạo tất cả minions
- Chạy Phase 1: Subgraph Expansion (Planner → Subgraph)
- Chạy Phase 2: Cause-Effect Reasoning (Causal → Evidence → Verifier → Synthesizer)
- Tổng hợp kết quả thành `ReasoningResult`
- Xử lý lỗi và tạo error result nếu cần

**Tại sao cần**: Đây là "bộ não" của hệ thống, điều phối workflow.

---

### 6. `factory.py` - Nhà Máy Tạo Orchestrator
**Ý nghĩa**: Hàm factory để tạo `GraphReasoningOrchestrator` một cách dễ dàng

**Chức năng**:
- Tạo các services mặc định (GraphClient, QdrantProvider, EmbeddingPipeline) nếu không được cung cấp
- Tạo các tool implementations
- Tạo orchestrator với các tools đã cấu hình
- Cho phép inject custom services nếu cần

**Tại sao cần**: 
- Đơn giản hóa việc sử dụng: `create_reasoning_orchestrator()` là đủ
- Linh hoạt: Có thể inject custom services để test hoặc customize

---

### 7. `README.md` - Tài Liệu Hướng Dẫn Sử Dụng
**Ý nghĩa**: Tài liệu kỹ thuật cho developers, hướng dẫn cách sử dụng hệ thống

**Nội dung**:
- Architecture overview
- Cách sử dụng (usage examples)
- Output contract (cấu trúc JSON output)
- Design principles
- Example questions

**Tại sao cần**: Giúp developers hiểu và sử dụng hệ thống.

---

### 8. `EXPLANATION.md` - Giải Thích Khái Niệm
**Ý nghĩa**: Tài liệu giải thích khái niệm, kiến trúc, và cách hoạt động (ít code, nhiều giải thích)

**Nội dung**:
- Tổng quan về hệ thống
- Giải thích hai giai đoạn
- Giải thích từng minion
- Nguyên tắc thiết kế
- Luồng hoạt động

**Tại sao cần**: Giúp hiểu "tại sao" và "như thế nào" thay vì chỉ "làm gì".

---

### 9. `example.py` - Ví Dụ Sử Dụng
**Ý nghĩa**: File Python chứa code ví dụ về cách sử dụng hệ thống

**Nội dung**:
- Tạo orchestrator
- Chạy reasoning với các câu hỏi mẫu
- In kết quả
- Export sang JSON

**Tại sao cần**: Developers có thể chạy file này để xem cách hệ thống hoạt động.

---

## 📁 Thư Mục: `app/core/reasoning/minions/`

### 10. `__init__.py` - File Khởi Tạo Module Minions
**Ý nghĩa**: Export tất cả các minion classes để dễ import

**Nội dung**: Export 6 minion classes:
- PlannerMinion
- SubgraphMinion
- CausalMinion
- EvidenceMinion
- VerifierMinion
- SynthesizerMinion

**Tại sao cần**: Cho phép import `from app.core.reasoning.minions import PlannerMinion`.

---

### 11. `base.py` - Class Cơ Sở Cho Tất Cả Minions
**Ý nghĩa**: Abstract base class định nghĩa interface chung cho tất cả minions

**Nội dung**:
- `BaseMinion`: Abstract class với:
  - Constructor nhận các tools (graph_tool, vector_tool, ...)
  - Property `name`: Tên minion (cho audit trail)
  - Method `execute()`: Abstract method mỗi minion phải implement
  - Method `_log()`: Helper để log với tên minion

**Tại sao cần**: 
- Đảm bảo tất cả minions có cùng interface
- Tránh code duplication (tất cả minions đều có tools và logging)
- Dễ test và maintain

---

### 12. `planner.py` - Minion Lập Kế Hoạch
**Ý nghĩa**: Phân tích câu hỏi và tạo kế hoạch thực thi

**Chức năng chính**:
- Extract entities từ câu hỏi (sử dụng EntityExtractor)
- Extract constraints (thời gian, ngưỡng điểm)
- Xác định strategy (causal_analysis, temporal_analysis)
- Xác định focus areas (scores, topic_mastery, progress, engagement)
- Tạo `ReasoningPlan` object

**Tại sao cần**: Bước đầu tiên, chuẩn bị cho các bước sau.

---

### 13. `subgraph.py` - Minion Thu Thập Dữ Liệu Graph
**Ý nghĩa**: Tạo Cypher queries và lấy subgraph từ Neo4j

**Chức năng chính**:
- Resolve entity IDs (chuyển tên thành ID thực tế)
- Generate Cypher queries dựa trên entities và constraints
- Execute queries và lấy kết quả
- Extract nodes và edges từ kết quả
- Format thành graph_sample (nodes + edges)

**Tại sao cần**: Cung cấp dữ liệu từ graph cho các minions sau.

---

### 14. `causal.py` - Minion Phân Tích Nhân Quả
**Ý nghĩa**: Kiểm tra các giả thuyết nhân quả và phát hiện patterns

**Chức năng chính**:
- Generate hypotheses dựa trên focus areas
- Test từng hypothesis:
  - Tìm bằng chứng ủng hộ (support)
  - Tìm bằng chứng phản đối (counter)
  - Tính confidence score (0-1)
  - Tính correlation strength
  - Kiểm tra temporal precedence
- Tạo `CausalFinding` objects

**Các hypotheses được test**:
- topic_mastery_affects_scores
- low_topic_mastery_causes_low_scores
- scores_affect_progress
- engagement_affects_outcomes
- temporal_improvement_pattern

**Tại sao cần**: Phân tích sâu để tìm ra insights có giá trị.

---

### 15. `evidence.py` - Minion Tổng Hợp Bằng Chứng
**Ý nghĩa**: Tập hợp tất cả bằng chứng từ graph và vector sources

**Chức năng chính**:
- Extract graph references từ graph_sample
- Extract paths (relationships) từ graph_sample
- Search text evidence từ Qdrant (vector search)
- Rerank text evidence để lấy những đoạn quan trọng nhất
- Tạo `EvidencePack` với graph_refs, paths, texts

**Tại sao cần**: Đảm bảo mọi claim đều có bằng chứng, tăng độ tin cậy.

---

### 16. `verifier.py` - Minion Kiểm Tra
**Ý nghĩa**: Kiểm tra logic, phát hiện gaps, đảm bảo không có hallucination

**Chức năng chính**:
- Kiểm tra mọi claim đều có evidence
- Kiểm tra graph references có node IDs hợp lệ
- Kiểm tra causal findings có đủ support
- Phát hiện logical gaps
- Phát hiện contradictions (mâu thuẫn)
- Kiểm tra timestamps có đầy đủ

**Tại sao cần**: Đảm bảo chất lượng và độ tin cậy của kết quả.

---

### 17. `synthesizer.py` - Minion Tổng Hợp Câu Trả Lời
**Ý nghĩa**: Viết câu trả lời cuối cùng dễ hiểu cho giáo viên

**Chức năng chính**:
- Tổng hợp findings thành câu trả lời dễ hiểu
- Format findings với confidence scores
- Tạo next actions (hành động đề xuất)
- Đảm bảo câu trả lời thân thiện với giáo viên

**Tại sao cần**: Chuyển đổi dữ liệu kỹ thuật thành insights dễ hiểu.

---

## 📊 Sơ Đồ Quan Hệ Giữa Các File

```
orchestrator.py (điều phối)
    ↓
    ├─→ planner.py (bước 1)
    ├─→ subgraph.py (bước 2)
    ├─→ causal.py (bước 3)
    ├─→ evidence.py (bước 4)
    ├─→ verifier.py (bước 5)
    └─→ synthesizer.py (bước 6)
    
Tất cả minions:
    ↓
    ├─→ base.py (kế thừa)
    ├─→ tools.py (sử dụng interfaces)
    └─→ tool_implementations.py (implementations)
    
Kết quả:
    ↓
    └─→ models.py (định nghĩa cấu trúc)
    
Sử dụng:
    ↓
    └─→ factory.py (tạo orchestrator)
```

---

## 🎯 Tóm Tắt Vai Trò Từng File

| File | Vai Trò | Loại |
|------|---------|------|
| `__init__.py` | Export module | Module |
| `models.py` | Định nghĩa data structures | Data |
| `tools.py` | Định nghĩa interfaces | Interface |
| `tool_implementations.py` | Triển khai tools | Implementation |
| `orchestrator.py` | Điều phối workflow | Controller |
| `factory.py` | Tạo orchestrator | Factory |
| `README.md` | Tài liệu kỹ thuật | Documentation |
| `EXPLANATION.md` | Giải thích khái niệm | Documentation |
| `example.py` | Ví dụ sử dụng | Example |
| `minions/__init__.py` | Export minions | Module |
| `minions/base.py` | Base class cho minions | Base Class |
| `minions/planner.py` | Phân tích câu hỏi | Worker |
| `minions/subgraph.py` | Lấy dữ liệu graph | Worker |
| `minions/causal.py` | Phân tích nhân quả | Worker |
| `minions/evidence.py` | Tổng hợp bằng chứng | Worker |
| `minions/verifier.py` | Kiểm tra logic | Worker |
| `minions/synthesizer.py` | Tổng hợp câu trả lời | Worker |

---

## 💡 Lưu Ý

- **Separation of Concerns**: Mỗi file có một trách nhiệm rõ ràng
- **Dependency Flow**: 
  - Minions → Tools (interfaces) → Tool Implementations → Services
  - Orchestrator → Minions → Tools
- **Testability**: Mỗi file có thể test độc lập
- **Maintainability**: Dễ tìm và sửa code khi cần













