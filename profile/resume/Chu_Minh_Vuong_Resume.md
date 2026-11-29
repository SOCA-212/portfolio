# CHU MINH VUONG
Hanoi, Vietnam · [fw.vuong.cm@gmail.com](mailto:fw.vuong.cm@gmail.com) · [LinkedIn](https://linkedin.com/in/vuong-cm) · [Portfolio](https://github.com/SOCA-212/portfolio)

**Industrial IoT | Data & AI | Manufacturing**

Industrial digital transformation engineer experienced in manufacturing systems, Industrial IoT, workflow automation, and enterprise integration. Combines manufacturing-domain knowledge with Python development, SQL, operational data analysis, and applied AI engineering. Builds practical RAG solutions for document-based knowledge retrieval and natural-language database querying.

## PROFESSIONAL EXPERIENCE

### KDDI Vietnam — Business Development Engineer
**Vietnam | 2022–Present**

- Deliver Industrial Digital Transformation and Industrial IoT solutions for manufacturing customers, including production monitoring, workflow systems, and operational dashboards.
- Develop Python applications, data-processing utilities, workflow automation, and REST API integrations for manufacturing and business operations.
- Collect, process, and analyze operational data to improve visibility and support data-informed decisions.
- Contribute to business analysis, solution design, project coordination, vendor management, and customer consulting.
- Coordinate with customer, vendor, and engineering teams to translate operational requirements into implementable solutions.

### Bamboo Airways — Software Engineer
**Vietnam | 2020–2021**

- Developed a Windows application for maintenance training and certification management.
- Developed a mobile application for aircraft fuel-consumption calculation on Android and iOS.

## SELECTED ENGINEERING PROJECTS

### [DB-RAG — Schema-Grounded Natural Language to SQL](https://github.com/SOCA-212/multi-rag/blob/main/db_rag/README.md)
**Python · LangGraph · SQLAlchemy · SQL Server · Qdrant · BM25 · Plotly**

- Built a natural-language interface for relational databases, grounding SQL generation in discovered physical schema and separately maintained business semantics.
- Developed schema knowledge preparation and hybrid retrieval for tables, columns, and relationships; normalized retrieved evidence into complete table and relationship context before SQL generation.
- Implemented constrained SQL generation, validation, and database execution, with adaptive failure-aware retries that reuse cached retrieval candidates rather than repeating the full retrieval process.
- Returned structured SQL and execution results with diagnostics and traceability; integrated with Streamlit, FastAPI, and Plotly for query-result presentation and visualization.

### [DOC-RAG — Document Retrieval-Augmented Generation](https://github.com/SOCA-212/multi-rag/blob/main/doc_rag/README.md)
**Python · LangGraph · OpenAI API · Qdrant · BM25 · Cross-Encoder**

- Built a document question-answering pipeline for PDF, DOCX, PPTX, and XLSX, combining page rendering, Vision-led semantic analysis, and optional OCR support.
- Designed context-aware semantic extraction that associates contextual regions with knowledge regions, then creates traceable semantic chunks while separating evidence content from search-oriented representations.
- Implemented requirement-level hybrid retrieval using dense vectors and BM25, Reciprocal Rank Fusion (RRF), and a local Cross-Encoder reranker, with an LLM-based reranker available as an alternative.
- Developed LangGraph workflows for query decomposition, retrieval, evidence deduplication, context-budget management, and grounded answer generation; integrated with Streamlit and FastAPI.

### Data Science & Computer Vision
**Python · Pandas · NumPy · Scikit-learn · OpenCV**

- Applied data wrangling, exploratory and statistical analysis, hypothesis testing, regression, classification, clustering, model evaluation, and visualization in learning and personal projects.
- Explored Decision Trees, Random Forests, SVM, PCA, t-SNE, and UMAP; developed computer-vision applications involving robotic camera tracking, pedestrian detection, and license-plate recognition.

### Manufacturing Systems, Industrial IoT & Automation
**Python · SQL · MQTT · Node-RED · Power Platform**

- Designed and delivered manufacturing workflow, production-monitoring, inventory-tracking, and operational-dashboard solutions.
- Built workflow automation using Power Automate, Power Apps, Dataverse, SharePoint, and Microsoft 365, including approvals, electronic forms, notifications, and OCR-enabled document processing.

## TECHNICAL SKILLS

- **Programming & data:** Python, SQL, C#, Pandas, NumPy, Scikit-learn
- **Databases & retrieval:** Microsoft SQL Server, PostgreSQL, Azure SQL, SQLAlchemy, Qdrant, BM25
- **AI & machine learning:** LLMs, RAG, LangGraph, embeddings, hybrid retrieval, reranking, regression, classification, clustering
- **Industrial & integration:** Industrial IoT, MQTT, Node-RED, REST APIs, system integration, workflow automation
- **Cloud & platforms:** AWS (EC2, Lambda, S3, RDS), Azure, Power BI, Power Platform, Git/GitHub

## EDUCATION & CERTIFICATIONS

**Hanoi University of Science and Technology** — B.Eng. in Control Engineering and Automation | 2014–2019  
GPA: 3.27/4.0 · Scholarship Recipient

**Certifications:** IBM Data Science Professional Certificate · AWS Certified Cloud Practitioner · PCAP – Certified Associate in Python Programming
