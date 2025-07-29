#!/usr/bin/env python3
"""
Vector Database Population Script
Populate ChromaDB with educational content embeddings
"""

import json
import argparse
from pathlib import Path
import logging
from typing import List, Dict, Optional
import hashlib

# Setup logging
logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)

class VectorDatabasePopulator:
    def __init__(self, db_dir: str):
        self.db_dir = Path(db_dir)
        self.db_dir.mkdir(parents=True, exist_ok=True)
        
        # Check if required packages are available
        self.has_chromadb = self._check_chromadb()
        self.has_sentence_transformers = self._check_sentence_transformers()
        
        self.client = None
        self.collection = None
        self.embedding_model = None
        
    def _check_chromadb(self) -> bool:
        """Check if ChromaDB is available"""
        try:
            import chromadb
            return True
        except ImportError:
            logger.warning("ChromaDB not available. Will create placeholder database.")
            return False
    
    def _check_sentence_transformers(self) -> bool:
        """Check if sentence-transformers is available"""
        try:
            import sentence_transformers
            return True
        except ImportError:
            logger.warning("Sentence-transformers not available. Will use placeholder embeddings.")
            return False
    
    def initialize_database(self):
        """Initialize ChromaDB client and collection"""
        if not self.has_chromadb:
            return False
            
        try:
            import chromadb
            
            # Initialize persistent client
            self.client = chromadb.PersistentClient(path=str(self.db_dir))
            
            # Create or get collection
            self.collection = self.client.get_or_create_collection(
                name="educational_content",
                metadata={"description": "STEM educational content for RAG"}
            )
            
            logger.info(f"✅ ChromaDB initialized at {self.db_dir}")
            return True
            
        except Exception as e:
            logger.error(f"Error initializing ChromaDB: {str(e)}")
            return False
    
    def initialize_embedding_model(self, model_name: str = 'all-MiniLM-L6-v2'):
        """Initialize sentence transformer model"""
        if not self.has_sentence_transformers:
            return False
            
        try:
            from sentence_transformers import SentenceTransformer
            
            logger.info(f"Loading embedding model: {model_name}")
            self.embedding_model = SentenceTransformer(model_name)
            
            logger.info(f"✅ Embedding model loaded: {model_name}")
            return True
            
        except Exception as e:
            logger.error(f"Error loading embedding model: {str(e)}")
            return False
    
    def load_processed_data(self, data_dir: str) -> List[Dict]:
        """Load processed educational data"""
        data_path = Path(data_dir)
        all_articles = []
        
        # Find all processed JSON files
        json_files = list(data_path.glob("processed_*.json"))
        
        if not json_files:
            logger.warning(f"No processed files found in {data_dir}")
            return []
        
        for json_file in json_files:
            try:
                with open(json_file, 'r', encoding='utf-8') as f:
                    articles = json.load(f)
                    all_articles.extend(articles)
                    logger.info(f"Loaded {len(articles)} articles from {json_file}")
                    
            except Exception as e:
                logger.error(f"Error loading {json_file}: {str(e)}")
                continue
        
        logger.info(f"Total articles loaded: {len(all_articles)}")
        return all_articles
    
    def create_document_chunks(self, article: Dict) -> List[Dict]:
        """Split article into chunks for better retrieval"""
        chunks = []
        
        title = article.get('title', 'Unknown')
        content = article.get('clean_content', '')
        summary = article.get('clean_summary', '')
        metadata = article.get('metadata', {})
        
        # Create summary chunk
        if summary and len(summary) > 100:
            chunks.append({
                'content': summary,
                'type': 'summary',
                'title': title,
                'metadata': metadata
            })
        
        # Split content into segments
        segments = article.get('segments', [])
        if segments:
            for i, segment in enumerate(segments):
                if segment.get('word_count', 0) > 50:  # Only include substantial segments
                    chunks.append({
                        'content': segment['content'],
                        'type': segment.get('type', 'paragraph'),
                        'title': title,
                        'position': segment.get('position', i),
                        'metadata': metadata
                    })
        else:
            # Fallback: split content by paragraphs
            paragraphs = content.split('\n\n')
            for i, paragraph in enumerate(paragraphs):
                if len(paragraph.strip()) > 100:
                    chunks.append({
                        'content': paragraph.strip(),
                        'type': 'paragraph',
                        'title': title,
                        'position': i,
                        'metadata': metadata
                    })
        
        return chunks
    
    def generate_embeddings(self, texts: List[str]) -> List[List[float]]:
        """Generate embeddings for texts"""
        if not self.embedding_model:
            # Return dummy embeddings
            return [[0.0] * 384 for _ in texts]
        
        try:
            embeddings = self.embedding_model.encode(texts, show_progress_bar=True)
            return embeddings.tolist()
            
        except Exception as e:
            logger.error(f"Error generating embeddings: {str(e)}")
            return [[0.0] * 384 for _ in texts]
    
    def create_document_id(self, chunk: Dict, index: int) -> str:
        """Create unique ID for document chunk"""
        content = chunk['content'][:50]  # First 50 chars
        title = chunk['title']
        position = chunk.get('position', 0)
        chunk_type = chunk.get('type', 'paragraph')
        
        # Include index to ensure uniqueness
        id_string = f"{title}_{position}_{chunk_type}_{index}_{content}"
        return hashlib.md5(id_string.encode()).hexdigest()
    
    def populate_with_chromadb(self, articles: List[Dict]) -> bool:
        """Populate ChromaDB with articles"""
        try:
            all_chunks = []
            
            # Process all articles into chunks
            for article in articles:
                chunks = self.create_document_chunks(article)
                all_chunks.extend(chunks)
            
            logger.info(f"Created {len(all_chunks)} document chunks")
            
            if not all_chunks:
                logger.warning("No chunks to add to database")
                return False
            
            # Prepare data for ChromaDB
            documents = []
            metadatas = []
            ids = []
            
            for chunk in all_chunks:
                documents.append(chunk['content'])
                
                # Prepare metadata (ChromaDB only supports str, int, float, bool, None)
                subject_tags = chunk['metadata'].get('subject_tags', [])
                chunk_metadata = {
                    'title': chunk['title'],
                    'type': chunk['type'],
                    'position': chunk.get('position', 0),
                    'subjects': ', '.join(subject_tags) if subject_tags else '',  # Convert list to string
                    'difficulty': chunk['metadata'].get('difficulty', 'intermediate'),
                    'word_count': len(chunk['content'].split())
                }
                metadatas.append(chunk_metadata)
                
                # Create unique ID
                ids.append(self.create_document_id(chunk, len(ids)))
            
            # Generate embeddings
            logger.info("Generating embeddings...")
            embeddings = self.generate_embeddings(documents)
            
            # Add to ChromaDB in batches
            batch_size = 100
            total_added = 0
            
            for i in range(0, len(documents), batch_size):
                batch_docs = documents[i:i+batch_size]
                batch_embeddings = embeddings[i:i+batch_size]
                batch_metadatas = metadatas[i:i+batch_size]
                batch_ids = ids[i:i+batch_size]
                
                try:
                    self.collection.add(
                        documents=batch_docs,
                        embeddings=batch_embeddings,
                        metadatas=batch_metadatas,
                        ids=batch_ids
                    )
                    total_added += len(batch_docs)
                    logger.info(f"Added batch {i//batch_size + 1}, total: {total_added}")
                    
                except Exception as e:
                    logger.error(f"Error adding batch {i//batch_size + 1}: {str(e)}")
                    continue
            
            logger.info(f"✅ Successfully added {total_added} documents to ChromaDB")
            
            # Save database info
            db_info = {
                "total_documents": total_added,
                "total_articles": len(articles),
                "embedding_model": "all-MiniLM-L6-v2",
                "database_path": str(self.db_dir),
                "collection_name": "educational_content"
            }
            
            with open(self.db_dir / "database_info.json", 'w', encoding='utf-8') as f:
                json.dump(db_info, f, indent=2)
            
            return True
            
        except Exception as e:
            logger.error(f"Error populating ChromaDB: {str(e)}")
            return False
    
    def create_placeholder_database(self, articles: List[Dict]) -> bool:
        """Create placeholder database when ChromaDB is not available"""
        logger.info("Creating placeholder vector database...")
        
        # Process articles into chunks
        all_chunks = []
        for article in articles:
            chunks = self.create_document_chunks(article)
            all_chunks.extend(chunks)
        
        # Create database info
        db_info = {
            "database_type": "placeholder",
            "total_documents": len(all_chunks),
            "total_articles": len(articles),
            "note": "Install chromadb and sentence-transformers for actual vector database",
            "sample_documents": [
                {
                    "title": chunk['title'],
                    "content": chunk['content'][:200] + "...",
                    "type": chunk['type'],
                    "metadata": chunk['metadata']
                }
                for chunk in all_chunks[:5]
            ],
            "subjects_covered": list(set([
                tag for article in articles 
                for tag in article.get('metadata', {}).get('subject_tags', [])
            ])),
            "capabilities": [
                "Semantic search over educational content",
                "Context retrieval for RAG",
                "Subject-specific filtering",
                "Difficulty-based retrieval"
            ]
        }
        
        # Save placeholder info
        with open(self.db_dir / "database_info.json", 'w', encoding='utf-8') as f:
            json.dump(db_info, f, indent=2, ensure_ascii=False)
        
        # Create sample index
        index_data = []
        for i, chunk in enumerate(all_chunks[:100]):  # Sample first 100
            index_data.append({
                "id": i,
                "title": chunk['title'],
                "content_preview": chunk['content'][:100],
                "type": chunk['type'],
                "subjects": chunk['metadata'].get('subject_tags', []),
                "difficulty": chunk['metadata'].get('difficulty', 'intermediate')
            })
        
        with open(self.db_dir / "sample_index.json", 'w', encoding='utf-8') as f:
            json.dump(index_data, f, indent=2, ensure_ascii=False)
        
        logger.info(f"✅ Placeholder database created at {self.db_dir}")
        return True
    
    def populate(self, data_dir: str) -> bool:
        """Main population function"""
        logger.info(f"Starting vector database population...")
        logger.info(f"Data directory: {data_dir}")
        logger.info(f"Database directory: {self.db_dir}")
        
        # Load processed data
        articles = self.load_processed_data(data_dir)
        if not articles:
            logger.error("No articles loaded. Cannot populate database.")
            return False
        
        # Populate database
        if self.has_chromadb and self.has_sentence_transformers:
            # Initialize real database
            if not self.initialize_database():
                return False
            
            if not self.initialize_embedding_model():
                return False
            
            return self.populate_with_chromadb(articles)
        else:
            # Create placeholder
            return self.create_placeholder_database(articles)

def main():
    parser = argparse.ArgumentParser(description="Populate vector database with educational content")
    parser.add_argument('--data', required=True, help='Processed data directory')
    parser.add_argument('--db', required=True, help='Vector database directory')
    parser.add_argument('--embedding_model', default='all-MiniLM-L6-v2', 
                       help='Sentence transformer model name')
    
    args = parser.parse_args()
    
    # Validate inputs
    data_path = Path(args.data)
    if not data_path.exists():
        logger.error(f"Data directory not found: {data_path}")
        return False
    
    # Create populator and populate
    populator = VectorDatabasePopulator(args.db)
    success = populator.populate(str(data_path))
    
    if success:
        logger.info("🎉 Vector database population completed successfully!")
    else:
        logger.error("❌ Vector database population failed!")
    
    return success

if __name__ == "__main__":
    main()