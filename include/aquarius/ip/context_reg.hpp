#pragma once
#include <aquarius/basic_context.hpp>
#include <aquarius/detail/flex_buffer.hpp>
#include <aquarius/error_code.hpp>
#include <aquarius/singleton.hpp>
#include <expected>
#include <shared_mutex>
#include <vector>

namespace aquarius
{
	template <typename Key, typename Func>
	class node
	{
		struct node_impl
		{
			char key;

			Func func;

			int32_t next;

			int32_t end;

			std::vector<node_impl*> children;
		};

	public:
		using function_type = Func;

		using key_t = Key;

	public:
		node()
			: root_ptr_(new node_impl())
		{}

		virtual ~node()
		{
			if (root_ptr_)
			{
				delete root_ptr_;
			}
		}

	public:
		bool add(key_t key, const function_type& func)
		{
			auto cur_node = root_ptr_;

			for (auto c : key)
			{
				auto it = std::find_if(cur_node->children.begin(), cur_node->children.end(),
									   [&](auto node) { return node->key == c; });

				if (it == cur_node->children.end())
				{
					auto n = std::make_shared<node_impl>(c);
					cur_node->children.push_back(n);
					cur_node = n;
				}
				else
				{
					return false;
				}

				cur_node->next++;
			}

			cur_node->func = func;
			cur_node->end++;

			return true;
		}

		function_type find(key_t key)
		{
			auto cur_node = root_ptr_;

			auto iter = key.begin();

			while (iter != key.end())
			{
				auto it = std::find_if(cur_node->children.begin(), cur_node->children.end(),
									   [&](auto node) { return node->key == *iter; });

				if (it == cur_node->children.end())
				{
					return nullptr;
				}
				else
				{
					cur_node = *it;
				}

				iter++;
			}

			return cur_node->func;
		}

	protected:
		node_impl* root_ptr_;
	};

	class context_reg : public singleton<context_reg>
	{
	public:
		using node_t = std::function<std::shared_ptr<context_base>()>;

	public:
		std::shared_ptr<context_base> get(const std::string& topic)
		{
			std::shared_lock lk(mutex_);

			auto iter = sys_contexts_.find(topic);
			if (iter == sys_contexts_.end())
			{
				auto it = contexts_.find(topic);
				if (it == contexts_.end())
				{
					return nullptr;
				}
				
				return it->second();
			}

			return iter->second();
		}

		template<typename T, typename... Args>
		bool put(const std::string& topic, Args&&... args)
		{
			std::unique_lock lk(mutex_);

			auto [_, result] = contexts_.insert({ topic, [...values = args] {return std::make_shared<T>(values...); } });

			return result;
		}

		template<typename T, typename... Args>
		bool put_sys(const std::string& topic, Args&&... args)
		{
			std::unique_lock lk(mutex_);

			auto [_, result] = sys_contexts_.insert({ topic, [...values = args] {return std::make_shared<T>(values...); } });

			return result;
		}

		void generate_topics(std::vector<std::string>& topics)
		{
			std::unique_lock lk(mutex_);

			for (auto& ctx : contexts_)
			{
				topics.push_back(ctx.first);
			}
		}

	private:
		std::shared_mutex mutex_;

		std::unordered_map<std::string, node_t> contexts_;

		std::shared_mutex sys_mutex_;

		std::unordered_map<std::string, node_t> sys_contexts_;
	};

	inline std::shared_ptr<context_base> mpc_get_context(const std::string& topic)
	{
		return context_reg::get_mutable_instance().get(topic);
	}

	template<typename T, typename... Args>
	inline bool mpc_put_context(const std::string& topic, bool system, Args&&... args)
	{
		return system ? context_reg::get_mutable_instance().put_sys<T>(topic, std::forward<Args>(args)...)
					  : context_reg::get_mutable_instance().put<T>(topic, std::forward<Args>(args)...);
	}

	inline void mpc_generate_topics(std::vector<std::string>& topics)
	{
		return context_reg::get_mutable_instance().generate_topics(topics);
	}
} // namespace aquarius